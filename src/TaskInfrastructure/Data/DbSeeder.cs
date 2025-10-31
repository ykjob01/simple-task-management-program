namespace TaskInfrastructure.Data;

using BCrypt.Net;
using Microsoft.EntityFrameworkCore;
using TaskCore.Entities;

public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext context)
    {
        // Apply pending migrations automatically
        await context.Database.MigrateAsync();
        
        // Check if data already exists
        if (context.Users.Any())
        {
            return;
        }

        // Create admin user
        var admin = new User
        {
            Username = "admin",
            Email = "admin@taskapp.com",
            PasswordHash = BCrypt.HashPassword("Admin123"),
            Role = "ADMIN"
        };

        // Create test user
        var testUser = new User
        {
            Username = "testuser",
            Email = "test@taskapp.com",
            PasswordHash = BCrypt.HashPassword("Test123"),
            Role = "USER"
        };

        context.Users.AddRange(admin, testUser);
        await context.SaveChangesAsync();

        // Create sample tasks for test user
        var tasks = new List<TaskItem>
        {
            new TaskItem
            {
                Title = "Complete project documentation",
                Description = "Write comprehensive API documentation",
                Priority = 2,
                Deadline = DateTime.UtcNow.AddDays(7),
                UserId = testUser.Id
            },
            new TaskItem
            {
                Title = "Review pull requests",
                Description = "Review and approve pending PRs",
                Priority = 1,
                Deadline = DateTime.UtcNow.AddDays(2),
                UserId = testUser.Id
            },
            new TaskItem
            {
                Title = "Setup CI/CD pipeline",
                Description = "Configure GitHub Actions for deployment",
                Priority = 1,
                Completed = true,
                UserId = testUser.Id
            }
        };

        context.Tasks.AddRange(tasks);
        await context.SaveChangesAsync();
    }
}