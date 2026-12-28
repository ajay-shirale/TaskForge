using System.ComponentModel.DataAnnotations;
using TaskForge.Api.Models;

namespace TaskForge.Api.Dtos;

// ---- Auth ----
public record RegisterRequest(
    [Required, StringLength(120, MinimumLength = 2)] string FullName,
    [Required, EmailAddress, StringLength(256)] string Email,
    [Required, StringLength(100, MinimumLength = 8)] string Password);

public record LoginRequest(
    [Required, EmailAddress] string Email,
    [Required] string Password);

public record AuthResponse(string Token, DateTime ExpiresAtUtc, UserDto User);
public record UserDto(int Id, string FullName, string Email, string Role);

// ---- Projects ----
public record ProjectRequest(
    [Required, StringLength(140, MinimumLength = 2)] string Name,
    [StringLength(1000)] string Description = "",
    [StringLength(9)] string Color = "#818CF8");

public record ProjectDto(int Id, string Name, string Description, string Color,
    int TotalTasks, int DoneTasks, double CompletionPercent, DateTime CreatedAtUtc);

// ---- Tasks ----
public record TaskRequest(
    [Required, StringLength(200, MinimumLength = 2)] string Title,
    [StringLength(2000)] string Description = "",
    TaskItemStatus Status = TaskItemStatus.Todo,
    TaskPriority Priority = TaskPriority.Medium,
    DateTime? DueDateUtc = null);

public record TaskDto(int Id, int ProjectId, string Title, string Description,
    TaskItemStatus Status, TaskPriority Priority, DateTime? DueDateUtc,
    bool IsOverdue, DateTime CreatedAtUtc, DateTime? CompletedAtUtc);

public record PagedResult<T>(IReadOnlyList<T> Items, int Page, int PageSize, int TotalCount, int TotalPages);

// ---- Dashboard ----
public record DashboardDto(
    int TotalProjects, int TotalTasks, int DoneTasks, int OverdueTasks,
    double CompletionPercent, IReadOnlyDictionary<string, int> TasksByStatus,
    IReadOnlyList<TaskDto> UpcomingTasks);
