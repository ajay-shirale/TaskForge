using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TaskForge.Api.Models;

namespace TaskForge.Api.Data;

/// <summary>Seeds a demo account with realistic projects/tasks on first run.</summary>
public static class DbSeeder
{
    public const string DemoEmail = "demo@taskforge.dev";
    public const string DemoPassword = "Demo@123";

    public static async Task SeedAsync(TaskForgeDbContext db)
    {
        if (await db.Users.AnyAsync()) return;

        var hasher = new PasswordHasher<User>();
        var demo = new User { FullName = "Ajay Shirale", Email = DemoEmail, Role = "Admin" };
        demo.PasswordHash = hasher.HashPassword(demo, DemoPassword);

        var now = DateTime.UtcNow;
        var api = new Project
        {
            Name = "Payments API Modernisation",
            Description = "Migrate the legacy payments service to ASP.NET Core with JWT auth.",
            Color = "#38BDF8",
            Owner = demo
        };
        var portal = new Project
        {
            Name = "Customer Portal (Angular)",
            Description = "Self-service portal with dashboards and document uploads.",
            Color = "#A78BFA",
            Owner = demo
        };

        api.Tasks = new List<TaskItem>
        {
            new() { Title = "Design JWT auth flow", Status = TaskItemStatus.Done, Priority = TaskPriority.High, DueDateUtc = now.AddDays(-6), CompletedAtUtc = now.AddDays(-5) },
            new() { Title = "Add EF Core migrations", Status = TaskItemStatus.Done, Priority = TaskPriority.Medium, DueDateUtc = now.AddDays(-4), CompletedAtUtc = now.AddDays(-3) },
            new() { Title = "Optimise slow reporting query", Status = TaskItemStatus.InProgress, Priority = TaskPriority.Critical, DueDateUtc = now.AddDays(-1) },
            new() { Title = "Swagger docs + examples", Status = TaskItemStatus.Review, Priority = TaskPriority.Low, DueDateUtc = now.AddDays(2) },
            new() { Title = "Load test checkout endpoint", Status = TaskItemStatus.Todo, Priority = TaskPriority.High, DueDateUtc = now.AddDays(5) },
        };
        portal.Tasks = new List<TaskItem>
        {
            new() { Title = "Kanban board component", Status = TaskItemStatus.InProgress, Priority = TaskPriority.High, DueDateUtc = now.AddDays(3) },
            new() { Title = "Route guards + interceptor", Status = TaskItemStatus.Done, Priority = TaskPriority.Medium, DueDateUtc = now.AddDays(-2), CompletedAtUtc = now.AddDays(-2) },
            new() { Title = "Accessibility pass (WCAG AA)", Status = TaskItemStatus.Todo, Priority = TaskPriority.Medium, DueDateUtc = now.AddDays(9) },
        };

        db.Users.Add(demo);
        db.Projects.AddRange(api, portal);
        await db.SaveChangesAsync();
    }
}
