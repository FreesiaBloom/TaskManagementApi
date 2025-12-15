namespace TaskManagementApi.Models;

/// <summary>
/// DTO (Data Transfer Object) for creating a new task
/// Think of this like the shape of data from your frontend form
/// 
/// WHY SEPARATE FROM THE ENTITY?
/// - API contracts should be stable and not change when DB schema changes
/// - You don't want to expose database IDs or internal fields
/// - Validation rules might be different for create vs update
/// - This is similar to TypeScript interfaces in your frontend!
/// </summary>
public class CreateTaskDto
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public TaskStatus Status { get; set; } = TaskStatus.Todo;
    public Priority Priority { get; set; } = Priority.Medium;
    public string? AssignedTo { get; set; }
}

/// <summary>
/// DTO for updating an existing task
/// Notice: All fields are optional (nullable) because you might only update one field
/// This is like a PATCH request in REST APIs
/// </summary>
public class UpdateTaskDto
{
    public string? Title { get; set; }
    public string? Description { get; set; }
    public TaskStatus? Status { get; set; }
    public Priority? Priority { get; set; }
    public string? AssignedTo { get; set; }
}

/// <summary>
/// DTO for returning task data to the client
/// This is what your API responses will look like
/// 
/// You could just return the entity, but using a separate DTO:
/// - Lets you control exactly what data is exposed
/// - Lets you add computed fields
/// - Prevents accidentally exposing sensitive data
/// </summary>
public class TaskDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public TaskStatus Status { get; set; }
    public Priority Priority { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public string? AssignedTo { get; set; }
    
    // Example of a computed field that doesn't exist in the database
    public bool IsOverdue => Status != TaskStatus.Done && 
                            Status != TaskStatus.Cancelled && 
                            CreatedAt < DateTime.UtcNow.AddDays(-7);
}
