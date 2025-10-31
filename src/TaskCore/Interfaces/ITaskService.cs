namespace TaskCore.Interfaces;

using TaskCore.DTOs;

public interface ITaskService
{
    Task<TaskResponseDto> CreateTaskAsync(Guid userId, TaskCreateDto dto);
    Task<TaskResponseDto> GetTaskByIdAsync(Guid taskId, Guid userId, bool isAdmin);
    Task<PagedResult<TaskResponseDto>> GetUserTasksAsync(
        Guid userId, 
        int page, 
        int pageSize,
        bool? completed,
        string? sortBy,
        bool sortDesc
    );
    Task<List<TaskResponseDto>> GetAllTasksAsync(); // Admin only
    Task<TaskResponseDto> UpdateTaskAsync(Guid taskId, Guid userId, TaskUpdateDto dto, bool isAdmin);
    Task<bool> DeleteTaskAsync(Guid taskId, Guid userId, bool isAdmin);
}