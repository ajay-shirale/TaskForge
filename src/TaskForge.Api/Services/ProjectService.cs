using Microsoft.EntityFrameworkCore;
using TaskForge.Api.Data;
using TaskForge.Api.Dtos;
using TaskForge.Api.Models;

namespace TaskForge.Api.Services;

public interface IProjectService
{
    Task<IReadOnlyList<ProjectDto>> ListAsync(int ownerId);
    Task<ProjectDto?> GetAsync(int ownerId, int projectId);
    Task<ProjectDto> CreateAsync(int ownerId, ProjectRequest request);
    Task<ProjectDto?> UpdateAsync(int ownerId, int projectId, ProjectRequest request);
    Task<bool> DeleteAsync(int ownerId, int projectId);
}

public class ProjectService(TaskForgeDbContext db) : IProjectService
{
    public async Task<IReadOnlyList<ProjectDto>> ListAsync(int ownerId)
    {
        var projects = await OwnedQuery(ownerId).AsNoTracking()
            .OrderByDescending(p => p.CreatedAtUtc)
            .ToListAsync();
        return projects.Select(ToDto).ToList();
    }

    public async Task<ProjectDto?> GetAsync(int ownerId, int projectId)
    {
        var project = await OwnedQuery(ownerId).AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == projectId);
        return project is null ? null : ToDto(project);
    }

    public async Task<ProjectDto> CreateAsync(int ownerId, ProjectRequest request)
    {
        var project = new Project
        {
            Name = request.Name.Trim(),
            Description = request.Description?.Trim() ?? string.Empty,
            Color = string.IsNullOrWhiteSpace(request.Color) ? "#818CF8" : request.Color,
            OwnerId = ownerId
        };
        db.Projects.Add(project);
        await db.SaveChangesAsync();
        return ToDto(project);
    }

    public async Task<ProjectDto?> UpdateAsync(int ownerId, int projectId, ProjectRequest request)
    {
        var project = await OwnedQuery(ownerId).FirstOrDefaultAsync(p => p.Id == projectId);
        if (project is null) return null;
        project.Name = request.Name.Trim();
        project.Description = request.Description?.Trim() ?? string.Empty;
        if (!string.IsNullOrWhiteSpace(request.Color)) project.Color = request.Color;
        await db.SaveChangesAsync();
        return ToDto(project);
    }

    public async Task<bool> DeleteAsync(int ownerId, int projectId)
    {
        var project = await OwnedQuery(ownerId).FirstOrDefaultAsync(p => p.Id == projectId);
        if (project is null) return false;
        db.Projects.Remove(project);
        await db.SaveChangesAsync();
        return true;
    }

    private IQueryable<Project> OwnedQuery(int ownerId) =>
        db.Projects.Include(p => p.Tasks).Where(p => p.OwnerId == ownerId);

    internal static ProjectDto ToDto(Project p)
    {
        var total = p.Tasks.Count;
        var done = p.Tasks.Count(t => t.Status == TaskItemStatus.Done);
        return new ProjectDto(p.Id, p.Name, p.Description, p.Color, total, done,
            total == 0 ? 0 : Math.Round(done * 100.0 / total, 1), p.CreatedAtUtc);
    }
}
