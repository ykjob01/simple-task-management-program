using System;

namespace TaskCore.Entities;

public class TaskItem
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Title { get; set; } = null!;
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? Deadline { get; set; }
    public bool Completed { get; set; } = false;
    public int Priority { get; set; } = 0; // 0=Low, 1=Medium, 2=High
    
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
}
