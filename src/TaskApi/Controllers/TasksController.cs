namespace TaskApi.Controllers;

using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskCore.DTOs;
using TaskCore.Interfaces;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class TasksController : ControllerBase
{
    private readonly ITaskService _taskService;

    public TasksController(ITaskService taskService)
    {
        _taskService = taskService;
    }

    private Guid GetUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return Guid.Parse(userIdClaim!);
    }

    private bool IsAdmin()
    {
        return User.IsInRole("ADMIN");
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<TaskResponseDto>>> CreateTask([FromBody] TaskCreateDto dto)
    {
        var userId = GetUserId();
        var result = await _taskService.CreateTaskAsync(userId, dto);
        return CreatedAtAction(nameof(GetTask), new { id = result.Id }, 
            ApiResponse<TaskResponseDto>.SuccessResponse(result, "Task created successfully"));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<TaskResponseDto>>> GetTask(Guid id)
    {
        var userId = GetUserId();
        var isAdmin = IsAdmin();
        var result = await _taskService.GetTaskByIdAsync(id, userId, isAdmin);
        return Ok(ApiResponse<TaskResponseDto>.SuccessResponse(result));
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<PagedResult<TaskResponseDto>>>> GetTasks(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] bool? completed = null,
        [FromQuery] string? sortBy = null,
        [FromQuery] bool sortDesc = false)
    {
        var userId = GetUserId();
        var result = await _taskService.GetUserTasksAsync(userId, page, pageSize, completed, sortBy, sortDesc);
        return Ok(ApiResponse<PagedResult<TaskResponseDto>>.SuccessResponse(result));
    }

    [Authorize(Roles = "ADMIN")]
    [HttpGet("all")]
    public async Task<ActionResult<ApiResponse<List<TaskResponseDto>>>> GetAllTasks()
    {
        var result = await _taskService.GetAllTasksAsync();
        return Ok(ApiResponse<List<TaskResponseDto>>.SuccessResponse(result));
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<ApiResponse<TaskResponseDto>>> UpdateTask(Guid id, [FromBody] TaskUpdateDto dto)
    {
        var userId = GetUserId();
        var isAdmin = IsAdmin();
        var result = await _taskService.UpdateTaskAsync(id, userId, dto, isAdmin);
        return Ok(ApiResponse<TaskResponseDto>.SuccessResponse(result, "Task updated successfully"));
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<ApiResponse<bool>>> DeleteTask(Guid id)
    {
        var userId = GetUserId();
        var isAdmin = IsAdmin();
        var result = await _taskService.DeleteTaskAsync(id, userId, isAdmin);
        return Ok(ApiResponse<bool>.SuccessResponse(result, "Task deleted successfully"));
    }
}