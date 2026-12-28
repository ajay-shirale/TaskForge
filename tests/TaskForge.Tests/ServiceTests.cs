using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using TaskForge.Api.Data;
using TaskForge.Api.Dtos;
using TaskForge.Api.Models;
using TaskForge.Api.Services;
using Xunit;

namespace TaskForge.Tests;

public class ServiceTests : IDisposable
{
    private readonly TaskForgeDbContext _db;
    private readonly IConfiguration _config;
    private readonly AuthService _auth;
    private readonly ProjectService _projects;
    private readonly TaskService _tasks;
    private readonly DashboardService _dashboard;

    public ServiceTests()
    {
        var options = new DbContextOptionsBuilder<TaskForgeDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        _db = new TaskForgeDbContext(options);
        _db.Database.EnsureCreated();
        _config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Jwt:Key"] = "test-signing-key-at-least-32-characters-long",
                ["Jwt:Issuer"] = "TaskForge.Api",
                ["Jwt:Audience"] = "TaskForge.Client",
                ["Jwt:ExpiryHours"] = "12"
            }).Build();
        _auth = new AuthService(_db, _config);
        _projects = new ProjectService(_db);
        _tasks = new TaskService(_db);
        _dashboard = new DashboardService(_db);
    }

    public void Dispose() => _db.Dispose();

    private async Task<int> RegisterUserAsync(string email = "ajay@test.dev")
    {
        var (response, error) = await _auth.RegisterAsync(
            new RegisterRequest("Ajay Shirale", email, "Password@123"));
        Assert.Null(error);
        return response!.User.Id;
    }

    // ---------- Auth ----------
    [Fact]
    public async Task Register_ReturnsTokenAndUser()
    {
        var (response, error) = await _auth.RegisterAsync(
            new RegisterRequest("Ajay Shirale", "ajay@test.dev", "Password@123"));
        Assert.Null(error);
        Assert.NotNull(response);
        Assert.False(string.IsNullOrWhiteSpace(response!.Token));
        Assert.Equal("ajay@test.dev", response.User.Email);
    }

    [Fact]
    public async Task Register_DuplicateEmail_Fails()
    {
        await RegisterUserAsync();
        var (response, error) = await _auth.RegisterAsync(
            new RegisterRequest("Other", "ajay@test.dev", "Password@123"));
        Assert.Null(response);
        Assert.NotNull(error);
    }

    [Fact]
    public async Task Login_WithCorrectPassword_Succeeds()
    {
        await RegisterUserAsync();
        var (response, error) = await _auth.LoginAsync(
            new LoginRequest("ajay@test.dev", "Password@123"));
        Assert.Null(error);
        Assert.NotNull(response);
    }

    [Fact]
    public async Task Login_WithWrongPassword_Fails()
    {
        await RegisterUserAsync();
        var (response, error) = await _auth.LoginAsync(
            new LoginRequest("ajay@test.dev", "WrongPass@1"));
        Assert.Null(response);
        Assert.Equal("Invalid email or password.", error);
    }

    // ---------- Ownership isolation ----------
    [Fact]
    public async Task Projects_AreIsolatedPerOwner()
    {
        var alice = await RegisterUserAsync("alice@test.dev");
        var bob = await RegisterUserAsync("bob@test.dev");
        var project = await _projects.CreateAsync(alice, new ProjectRequest("Alice project"));

        Assert.Single(await _projects.ListAsync(alice));
        Assert.Empty(await _projects.ListAsync(bob));
        Assert.Null(await _projects.GetAsync(bob, project.Id));
        Assert.Null(await _projects.UpdateAsync(bob, project.Id, new ProjectRequest("Hijacked")));
        Assert.False(await _projects.DeleteAsync(bob, project.Id));
    }

    [Fact]
    public async Task Tasks_CannotBeAddedToAnotherUsersProject()
    {
        var alice = await RegisterUserAsync("alice@test.dev");
        var bob = await RegisterUserAsync("bob@test.dev");
        var project = await _projects.CreateAsync(alice, new ProjectRequest("Alice project"));

        var created = await _tasks.CreateAsync(bob, project.Id, new TaskRequest("Sneaky task"));
        Assert.Null(created);
        Assert.Null(await _tasks.ListAsync(bob, project.Id, null, null, null, 1, 20));
    }

    // ---------- Task filtering / pagination ----------
    [Fact]
    public async Task Tasks_FilterByStatusPriorityAndSearch()
    {
        var owner = await RegisterUserAsync();
        var project = await _projects.CreateAsync(owner, new ProjectRequest("Board"));
        await _tasks.CreateAsync(owner, project.Id,
            new TaskRequest("Fix login bug", "", TaskItemStatus.Todo, TaskPriority.Critical));
        await _tasks.CreateAsync(owner, project.Id,
            new TaskRequest("Write docs", "", TaskItemStatus.Done, TaskPriority.Low));
        await _tasks.CreateAsync(owner, project.Id,
            new TaskRequest("Login page redesign", "", TaskItemStatus.InProgress, TaskPriority.High));

        var todo = await _tasks.ListAsync(owner, project.Id, TaskItemStatus.Todo, null, null, 1, 20);
        Assert.Equal(1, todo!.TotalCount);
        Assert.Equal("Fix login bug", todo.Items[0].Title);

        var critical = await _tasks.ListAsync(owner, project.Id, null, TaskPriority.Critical, null, 1, 20);
        Assert.Equal(1, critical!.TotalCount);

        var search = await _tasks.ListAsync(owner, project.Id, null, null, "login", 1, 20);
        Assert.Equal(2, search!.TotalCount);
    }

    [Fact]
    public async Task Tasks_Pagination_Works()
    {
        var owner = await RegisterUserAsync();
        var project = await _projects.CreateAsync(owner, new ProjectRequest("Board"));
        for (var i = 1; i <= 25; i++)
            await _tasks.CreateAsync(owner, project.Id, new TaskRequest($"Task {i:00}"));

        var page2 = await _tasks.ListAsync(owner, project.Id, null, null, null, 2, 10);
        Assert.Equal(25, page2!.TotalCount);
        Assert.Equal(3, page2.TotalPages);
        Assert.Equal(10, page2.Items.Count);

        var page3 = await _tasks.ListAsync(owner, project.Id, null, null, null, 3, 10);
        Assert.Equal(5, page3!.Items.Count);
    }

    [Fact]
    public async Task Task_MarkedDone_SetsCompletedAt_AndReopenClearsIt()
    {
        var owner = await RegisterUserAsync();
        var project = await _projects.CreateAsync(owner, new ProjectRequest("Board"));
        var task = await _tasks.CreateAsync(owner, project.Id, new TaskRequest("Ship it"));

        var done = await _tasks.UpdateAsync(owner, task!.Id,
            new TaskRequest("Ship it", "", TaskItemStatus.Done));
        Assert.NotNull(done!.CompletedAtUtc);

        var reopened = await _tasks.UpdateAsync(owner, task.Id,
            new TaskRequest("Ship it", "", TaskItemStatus.InProgress));
        Assert.Null(reopened!.CompletedAtUtc);
    }

    // ---------- Dashboard ----------
    [Fact]
    public async Task Dashboard_ComputesCountsOverdueAndCompletion()
    {
        var owner = await RegisterUserAsync();
        var project = await _projects.CreateAsync(owner, new ProjectRequest("Board"));
        await _tasks.CreateAsync(owner, project.Id,
            new TaskRequest("Done task", "", TaskItemStatus.Done));
        await _tasks.CreateAsync(owner, project.Id,
            new TaskRequest("Overdue task", "", TaskItemStatus.Todo, TaskPriority.High,
                DateTime.UtcNow.AddDays(-2)));
        await _tasks.CreateAsync(owner, project.Id,
            new TaskRequest("Future task", "", TaskItemStatus.InProgress, TaskPriority.Medium,
                DateTime.UtcNow.AddDays(3)));

        var summary = await _dashboard.GetSummaryAsync(owner);
        Assert.Equal(1, summary.TotalProjects);
        Assert.Equal(3, summary.TotalTasks);
        Assert.Equal(1, summary.DoneTasks);
        Assert.Equal(1, summary.OverdueTasks);
        Assert.Equal(33.3, summary.CompletionPercent);
        Assert.Equal(1, summary.TasksByStatus["Todo"]);
        Assert.Equal(2, summary.UpcomingTasks.Count);
    }

    [Fact]
    public async Task Project_Stats_ReflectTaskCompletion()
    {
        var owner = await RegisterUserAsync();
        var project = await _projects.CreateAsync(owner, new ProjectRequest("Board"));
        await _tasks.CreateAsync(owner, project.Id, new TaskRequest("A", "", TaskItemStatus.Done));
        await _tasks.CreateAsync(owner, project.Id, new TaskRequest("B", "", TaskItemStatus.Todo));

        var fetched = await _projects.GetAsync(owner, project.Id);
        Assert.Equal(2, fetched!.TotalTasks);
        Assert.Equal(1, fetched.DoneTasks);
        Assert.Equal(50.0, fetched.CompletionPercent);
    }
}
