using System;

namespace TaskCore.Entities;

public class User
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Username { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string PasswordHash { get; set; } = null!;
    public string Role { get; set; } = "USER"; // USER, ADMIN
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    public ICollection<TaskItem> Tasks { get; set; } = new List<TaskItem>();
}
