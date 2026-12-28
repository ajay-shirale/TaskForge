using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskForge.Api.Dtos;
using TaskForge.Api.Models;
using TaskForge.Api.Services;

namespace TaskForge.Api.Controllers;

public abstract class ApiControllerBase : ControllerBase
{
    protected int CurrentUserId =>
        int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? throw new UnauthorizedAccessException("Missing user id claim."));
}

[ApiController]
[Route("api/[controller]")]
public class AuthController(IAuthService auth) : ApiControllerBase
{
    [HttpPost("register")]
    [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Register(RegisterRequest request)
    {
        var (response, error) = await auth.RegisterAsync(request);
        return error is not null
            ? Problem(detail: error, statusCode: StatusCodes.Status400BadRequest, title: "Registration failed")
            : CreatedAtAction(nameof(Me), response);
    }

    [HttpPost("login")]
    [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login(LoginRequest request)
    {
        var (response, error) = await auth.LoginAsync(request);
        return error is not null
            ? Problem(detail: error, statusCode: StatusCodes.Status401Unauthorized, title: "Login failed")
            : Ok(response);
    }

    [Authorize]
    [HttpGet("me")]
    public async Task<IActionResult> Me()
    {
        var user = await auth.GetByIdAsync(CurrentUserId);
        return user is null ? NotFound() : Ok(user);
    }
}

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class ProjectsController(IProjectService projects) : ApiControllerBase
{
    [HttpGet]
    public async Task<IActionResult> List() => Ok(await projects.ListAsync(CurrentUserId));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int id)
    {
        var project = await projects.GetAsync(CurrentUserId, id);
        return project is null ? NotFound() : Ok(project);
    }

    [HttpPost]
    public async Task<IActionResult> Create(ProjectRequest request)
    {
        var created = await projects.CreateAsync(CurrentUserId, request);
        return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, ProjectRequest request)
    {
        var updated = await projects.UpdateAsync(CurrentUserId, id, request);
        return updated is null ? NotFound() : Ok(updated);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id) =>
        await projects.DeleteAsync(CurrentUserId, id) ? NoContent() : NotFound();
}

[ApiController]
[Authorize]
[Route("api")]
public class TasksController(ITaskService tasks) : ApiControllerBase
{
    [HttpGet("projects/{projectId:int}/tasks")]
    public async Task<IActionResult> List(int projectId, [FromQuery] TaskItemStatus? status,
        [FromQuery] TaskPriority? priority, [FromQuery] string? search,
        [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        var result = await tasks.ListAsync(CurrentUserId, projectId, status, priority, search, page, pageSize);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpPost("projects/{projectId:int}/tasks")]
    public async Task<IActionResult> Create(int projectId, TaskRequest request)
    {
        var created = await tasks.CreateAsync(CurrentUserId, projectId, request);
        return created is null ? NotFound() : Created($"/api/tasks/{created.Id}", created);
    }

    [HttpPut("tasks/{id:int}")]
    public async Task<IActionResult> Update(int id, TaskRequest request)
    {
        var updated = await tasks.UpdateAsync(CurrentUserId, id, request);
        return updated is null ? NotFound() : Ok(updated);
    }

    [HttpDelete("tasks/{id:int}")]
    public async Task<IActionResult> Delete(int id) =>
        await tasks.DeleteAsync(CurrentUserId, id) ? NoContent() : NotFound();
}

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class DashboardController(IDashboardService dashboard) : ApiControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get() => Ok(await dashboard.GetSummaryAsync(CurrentUserId));
}
