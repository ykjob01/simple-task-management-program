namespace TaskCore.DTOs;

public record TaskCreateDto(
    string Title,
    string? Description,
    DateTime? Deadline,
    int Priority
);

public record TaskUpdateDto(
    string Title,
    string? Description,
    DateTime? Deadline,
    int Priority,
    bool Completed
);

public class TaskResponseDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? Deadline { get; set; }
    public bool Completed { get; set; }
    public int Priority { get; set; }
    public Guid UserId { get; set; }
    public string Username { get; set; } = string.Empty;
}


public record PagedResult<T>(
    List<T> Items,
    int Page,
    int PageSize,
    int TotalCount,
    int TotalPages
);