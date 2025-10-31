namespace TaskApi.Services;

using AutoMapper;
using TaskCore.DTOs;
using TaskCore.Entities;
using TaskCore.Interfaces;

public class TaskService : ITaskService
{
    private readonly ITaskRepository _taskRepository;
    private readonly IMapper _mapper;

    public TaskService(ITaskRepository taskRepository, IMapper mapper)
    {
        _taskRepository = taskRepository;
        _mapper = mapper;
    }

    public async Task<TaskResponseDto> CreateTaskAsync(Guid userId, TaskCreateDto dto)
    {
        var task = new TaskItem
        {
            Title = dto.Title,
            Description = dto.Description,
            Deadline = dto.Deadline,
            Priority = dto.Priority,
            UserId = userId
        };

        var created = await _taskRepository.CreateAsync(task);
        var result = await _taskRepository.GetByIdAsync(created.Id);
        
        return _mapper.Map<TaskResponseDto>(result);
    }

    public async Task<TaskResponseDto> GetTaskByIdAsync(Guid taskId, Guid userId, bool isAdmin)
    {
        var task = await _taskRepository.GetByIdAsync(taskId);
        
        if (task == null)
        {
            throw new Exception("Task not found");
        }

        // Check permission
        if (!isAdmin && task.UserId != userId)
        {
            throw new UnauthorizedAccessException("You don't have permission to access this task");
        }

        return _mapper.Map<TaskResponseDto>(task);
    }

    public async Task<PagedResult<TaskResponseDto>> GetUserTasksAsync(
        Guid userId,
        int page,
        int pageSize,
        bool? completed,
        string? sortBy,
        bool sortDesc)
    {
        var (items, totalCount) = await _taskRepository.GetPagedAsync(
            userId, page, pageSize, completed, sortBy, sortDesc);

        var taskDtos = _mapper.Map<List<TaskResponseDto>>(items);
        var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

        return new PagedResult<TaskResponseDto>(
            taskDtos, page, pageSize, totalCount, totalPages);
    }

    public async Task<List<TaskResponseDto>> GetAllTasksAsync()
    {
        var tasks = await _taskRepository.GetAllAsync();
        return _mapper.Map<List<TaskResponseDto>>(tasks);
    }

    public async Task<TaskResponseDto> UpdateTaskAsync(
        Guid taskId, Guid userId, TaskUpdateDto dto, bool isAdmin)
    {
        var task = await _taskRepository.GetByIdAsync(taskId);
        
        if (task == null)
        {
            throw new Exception("Task not found");
        }

        // Check permission
        if (!isAdmin && task.UserId != userId)
        {
            throw new UnauthorizedAccessException("You don't have permission to update this task");
        }

        // Update properties
        task.Title = dto.Title;
        task.Description = dto.Description;
        task.Deadline = dto.Deadline;
        task.Priority = dto.Priority;
        task.Completed = dto.Completed;

        var updated = await _taskRepository.UpdateAsync(task);
        return _mapper.Map<TaskResponseDto>(updated);
    }

    public async Task<bool> DeleteTaskAsync(Guid taskId, Guid userId, bool isAdmin)
    {
        var task = await _taskRepository.GetByIdAsync(taskId);
        
        if (task == null)
        {
            throw new Exception("Task not found");
        }

        // Check permission
        if (!isAdmin && task.UserId != userId)
        {
            throw new UnauthorizedAccessException("You don't have permission to delete this task");
        }

        return await _taskRepository.DeleteAsync(taskId);
    }
}