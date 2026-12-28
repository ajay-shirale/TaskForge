using Microsoft.EntityFrameworkCore;
using TaskForge.Api.Data;
using TaskForge.Api.Dtos;
using TaskForge.Api.Models;

namespace TaskForge.Api.Services;

public interface ITaskService
{
    Task<PagedResult<TaskDto>?> ListAsync(int ownerId, int projectId, TaskItemStatus? status,
        TaskPriority? priority, string? search, int page, int pageSize);
    Task<TaskDto?> CreateAsync(int ownerId, int projectId, TaskRequest request);
    Task<TaskDto?> UpdateAsync(int ownerId, int taskId, TaskRequest request);
    Task<bool> DeleteAsync(int ownerId, int taskId);
}

public class TaskService(TaskForgeDbContext db) : ITaskService
{
    public async Task<PagedResult<TaskDto>?> ListAsync(int ownerId, int projectId,
        TaskItemStatus? status, TaskPriority? priority, string? search, int page, int pageSize)
    {
        if (!await OwnsProjectAsync(ownerId, projectId)) return null;

        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var query = db.Tasks.AsNoTracking().Where(t => t.ProjectId == projectId);
        if (status.HasValue) query = query.Where(t => t.Status == status.Value);
        if (priority.HasValue) query = query.Where(t => t.Priority == priority.Value);
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(t => t.Title.ToLower().Contains(term)
                                  || t.Description.ToLower().Contains(term));
        }

        var total = await query.CountAsync();
        var items = await query
            .OrderBy(t => t.Status).ThenByDescending(t => t.Priority)
            .ThenBy(t => t.DueDateUtc ?? DateTime.MaxValue)
            .Skip((page - 1) * pageSize).Take(pageSize)
            .ToListAsync();

        return new PagedResult<TaskDto>(items.Select(ToDto).ToList(), page, pageSize,
            total, (int)Math.Ceiling(total / (double)pageSize));
    }

    public async Task<TaskDto?> CreateAsync(int ownerId, int projectId, TaskRequest request)
    {
        if (!await OwnsProjectAsync(ownerId, projectId)) return null;
        var task = new TaskItem { ProjectId = projectId };
        Apply(task, request);
        db.Tasks.Add(task);
        await db.SaveChangesAsync();
        return ToDto(task);
    }

    public async Task<TaskDto?> UpdateAsync(int ownerId, int taskId, TaskRequest request)
    {
        var task = await db.Tasks
            .FirstOrDefaultAsync(t => t.Id == taskId && t.Project!.OwnerId == ownerId);
        if (task is null) return null;
        Apply(task, request);
        await db.SaveChangesAsync();
        return ToDto(task);
    }

    public async Task<bool> DeleteAsync(int ownerId, int taskId)
    {
        var task = await db.Tasks
            .FirstOrDefaultAsync(t => t.Id == taskId && t.Project!.OwnerId == ownerId);
        if (task is null) return false;
        db.Tasks.Remove(task);
        await db.SaveChangesAsync();
        return true;
    }

    private Task<bool> OwnsProjectAsync(int ownerId, int projectId) =>
        db.Projects.AnyAsync(p => p.Id == projectId && p.OwnerId == ownerId);

    private static void Apply(TaskItem task, TaskRequest r)
    {
        task.Title = r.Title.Trim();
        task.Description = r.Description?.Trim() ?? string.Empty;
        task.Status = r.Status;
        task.Priority = r.Priority;
        task.DueDateUtc = r.DueDateUtc;
        task.CompletedAtUtc = r.Status == TaskItemStatus.Done
            ? task.CompletedAtUtc ?? DateTime.UtcNow
            : null;
    }

    internal static TaskDto ToDto(TaskItem t) => new(
        t.Id, t.ProjectId, t.Title, t.Description, t.Status, t.Priority, t.DueDateUtc,
        t.DueDateUtc.HasValue && t.DueDateUtc.Value < DateTime.UtcNow && t.Status != TaskItemStatus.Done,
        t.CreatedAtUtc, t.CompletedAtUtc);
}

public interface IDashboardService
{
    Task<DashboardDto> GetSummaryAsync(int ownerId);
}

public class DashboardService(TaskForgeDbContext db) : IDashboardService
{
    public async Task<DashboardDto> GetSummaryAsync(int ownerId)
    {
        var projects = await db.Projects.AsNoTracking()
            .Where(p => p.OwnerId == ownerId).Include(p => p.Tasks).ToListAsync();
        var tasks = projects.SelectMany(p => p.Tasks).ToList();
        var now = DateTime.UtcNow;
        var done = tasks.Count(t => t.Status == TaskItemStatus.Done);

        var byStatus = Enum.GetValues<TaskItemStatus>()
            .ToDictionary(s => s.ToString(), s => tasks.Count(t => t.Status == s));

        var upcoming = tasks
            .Where(t => t.Status != TaskItemStatus.Done && t.DueDateUtc.HasValue)
            .OrderBy(t => t.DueDateUtc).Take(5)
            .Select(TaskService.ToDto).ToList();

        return new DashboardDto(
            projects.Count, tasks.Count, done,
            tasks.Count(t => t.DueDateUtc.HasValue && t.DueDateUtc.Value < now && t.Status != TaskItemStatus.Done),
            tasks.Count == 0 ? 0 : Math.Round(done * 100.0 / tasks.Count, 1),
            byStatus, upcoming);
    }
}
