namespace TaskInfrastructure.Repositories;

using Microsoft.EntityFrameworkCore;
using TaskCore.Entities;
using TaskCore.Interfaces;
using TaskInfrastructure.Data;

public class TaskRepository : ITaskRepository
{
    private readonly AppDbContext _context;

    public TaskRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<TaskItem?> GetByIdAsync(Guid id)
    {
        return await _context.Tasks
            .Include(t => t.User)
            .FirstOrDefaultAsync(t => t.Id == id);
    }

    public async Task<List<TaskItem>> GetByUserIdAsync(Guid userId)
    {
        return await _context.Tasks
            .Where(t => t.UserId == userId)
            .Include(t => t.User)
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync();
    }

    public async Task<(List<TaskItem> Items, int TotalCount)> GetPagedAsync(
        Guid userId,
        int page,
        int pageSize,
        bool? completed = null,
        string? sortBy = null,
        bool sortDesc = false)
    {
        var query = _context.Tasks
            .Where(t => t.UserId == userId)
            .Include(t => t.User)
            .AsQueryable();

        // Filter by completed status
        if (completed.HasValue)
        {
            query = query.Where(t => t.Completed == completed.Value);
        }

        // Sorting
        query = sortBy?.ToLower() switch
        {
            "title" => sortDesc ? query.OrderByDescending(t => t.Title) : query.OrderBy(t => t.Title),
            "deadline" => sortDesc ? query.OrderByDescending(t => t.Deadline) : query.OrderBy(t => t.Deadline),
            "priority" => sortDesc ? query.OrderByDescending(t => t.Priority) : query.OrderBy(t => t.Priority),
            "completed" => sortDesc ? query.OrderByDescending(t => t.Completed) : query.OrderBy(t => t.Completed),
            _ => sortDesc ? query.OrderByDescending(t => t.CreatedAt) : query.OrderBy(t => t.CreatedAt)
        };

        var totalCount = await query.CountAsync();
        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items, totalCount);
    }

    public async Task<List<TaskItem>> GetAllAsync()
    {
        return await _context.Tasks
            .Include(t => t.User)
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync();
    }

    public async Task<TaskItem> CreateAsync(TaskItem task)
    {
        _context.Tasks.Add(task);
        await _context.SaveChangesAsync();
        return task;
    }

    public async Task<TaskItem> UpdateAsync(TaskItem task)
    {
        _context.Tasks.Update(task);
        await _context.SaveChangesAsync();
        return task;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var task = await _context.Tasks.FindAsync(id);
        if (task == null) return false;

        _context.Tasks.Remove(task);
        await _context.SaveChangesAsync();
        return true;
    }
}
