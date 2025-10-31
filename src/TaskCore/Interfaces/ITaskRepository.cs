namespace TaskCore.Interfaces;

using TaskCore.Entities;

public interface ITaskRepository
{
    Task<TaskItem?> GetByIdAsync(Guid id);
    Task<List<TaskItem>> GetByUserIdAsync(Guid userId);
    Task<(List<TaskItem> Items, int TotalCount)> GetPagedAsync(
        Guid userId, 
        int page, 
        int pageSize,
        bool? completed = null,
        string? sortBy = null,
        bool sortDesc = false
    );
    Task<List<TaskItem>> GetAllAsync(); // For admin
    Task<TaskItem> CreateAsync(TaskItem task);
    Task<TaskItem> UpdateAsync(TaskItem task);
    Task<bool> DeleteAsync(Guid id);
}