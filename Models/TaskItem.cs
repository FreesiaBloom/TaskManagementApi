namespace TaskManagementApi.Models;

/// <summary>
/// Domain Model - represents a task in your database
/// This is also called an "Entity" in Entity Framework
/// </summary>
public class TaskItem
{
    // Primary key - EF Core will automatically make this the ID
    public int Id { get; set; }
    
    // Required fields - the '!' tells C# this won't be null
    // (you'll set it before saving to database)
    public string Title { get; set; } = string.Empty;
    
    // Optional description
    public string? Description { get; set; }
    
    // Task status - using an enum for type safety
    public TaskStatus Status { get; set; } = TaskStatus.Todo;
    
    // Priority level
    public Priority Priority { get; set; } = Priority.Medium;
    
    // Timestamps - good practice for all entities
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    
    // Who owns this task
    public string? AssignedTo { get; set; }
}

/// <summary>
/// Enum for task status - much better than using strings!
/// In Angular/React you might use string literals, but C# enums are type-safe
/// </summary>
public enum TaskStatus
{
    Todo = 0,
    InProgress = 1,
    Done = 2,
    Cancelled = 3
}

public enum Priority
{
    Low = 0,
    Medium = 1,
    High = 2,
    Critical = 3
}
