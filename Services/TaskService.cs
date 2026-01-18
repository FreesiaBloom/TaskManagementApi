using Microsoft.EntityFrameworkCore;
using TaskManagementApi.Data;
using TaskManagementApi.Models;
using TaskStatus = TaskManagementApi.Models.TaskStatus;

namespace TaskManagementApi.Services;

/// <summary>
/// Service interface - defines the contract for task operations
/// Using interfaces is a best practice in C# because it:
/// - Makes code testable (you can mock the interface in tests)
/// - Follows Dependency Inversion Principle (SOLID)
/// - Makes it easy to swap implementations
/// </summary>
public interface ITaskService
{
    Task<IEnumerable<TaskDto>> GetAllTasksAsync();
    Task<TaskDto?> GetTaskByIdAsync(int id);
    Task<TaskDto> CreateTaskAsync(CreateTaskDto createDto);
    Task<TaskDto?> UpdateTaskAsync(int id, UpdateTaskDto updateDto);
    Task<bool> DeleteTaskAsync(int id);
    Task<IEnumerable<TaskDto>> GetTasksByStatusAsync(TaskStatus status);
    Task<IEnumerable<TaskDto>> GetTasksByPriorityAsync(Priority priority);
    Task<IEnumerable<TaskDto>> GetTasksByTitleAsync(string term);
}

/// <summary>
/// Service implementation - contains your business logic
/// 
/// WHY USE A SERVICE LAYER?
/// - Controllers should be thin - just handle HTTP concerns
/// - Business logic should be reusable (maybe you'll need it in a background job later)
/// - Easier to test business logic separately from HTTP layer
/// - This pattern is similar to services in Angular!
/// </summary>
public class TaskService : ITaskService
{
    private readonly TaskDbContext _context;

    // Dependency Injection - the framework provides the DbContext
    public TaskService(TaskDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Get all tasks from database
    /// Notice: Methods are async and return Task<T>
    /// This is C#'s way of handling promises - similar to async/await in JavaScript!
    /// </summary>
    public async Task<IEnumerable<TaskDto>> GetAllTasksAsync()
    {
        // LINQ query - reads like SQL but type-safe
        // This is similar to array methods in JS: filter, map, etc.
        return await _context.Tasks
            .Select(t => MapToDto(t))  // Transform entity to DTO
            .ToListAsync();             // Execute query and get results
    }

    public async Task<TaskDto?> GetTaskByIdAsync(int id)
    {
        var task = await _context.Tasks.FindAsync(id).ConfigureAwait(false);
        return task == null ? null : MapToDto(task);
    }

    public async Task<TaskDto> CreateTaskAsync(CreateTaskDto createDto)
    {
        // Business logic validation now handled in FluentValidation validators
        // This keeps the service focused on data operations

        // Map DTO to entity
        var task = new TaskItem
        {
            Title = createDto.Title,
            Description = createDto.Description,
            Status = createDto.Status,
            Priority = createDto.Priority,
            AssignedTo = createDto.AssignedTo,
            CreatedAt = DateTime.UtcNow
        };

        // Add to database context (this doesn't save yet!)
        _context.Tasks.Add(task);
        
        // SaveChangesAsync actually writes to database
        // It returns the number of records affected
        await _context.SaveChangesAsync();

        return MapToDto(task);
    }

    public async Task<TaskDto?> UpdateTaskAsync(int id, UpdateTaskDto updateDto)
    {
        var task = await _context.Tasks.FindAsync(id);
        if (task == null)
            return null;

        // Business logic validation now handled in FluentValidation validators
        // This keeps the service focused on data operations

        // Only update fields that were provided (not null)
        if (updateDto.Title != null)
            task.Title = updateDto.Title;
        
        if (updateDto.Description != null)
            task.Description = updateDto.Description;
        
        if (updateDto.Status.HasValue)
        {
            task.Status = updateDto.Status.Value;
            // If marking as done, set completed timestamp
            if (task.Status == TaskStatus.Done && task.CompletedAt == null)
                task.CompletedAt = DateTime.UtcNow;
        }
        
        if (updateDto.Priority.HasValue)
            task.Priority = updateDto.Priority.Value;
        
        if (updateDto.AssignedTo != null)
            task.AssignedTo = updateDto.AssignedTo;

        task.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return MapToDto(task);
    }

    public async Task<bool> DeleteTaskAsync(int id)
    {
        var task = await _context.Tasks.FindAsync(id);
        if (task == null)
            return false;

        _context.Tasks.Remove(task);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<IEnumerable<TaskDto>> GetTasksByStatusAsync(TaskStatus status)
    {
        // Example of LINQ filtering - similar to JS .filter()
        return await _context.Tasks
            .Where(t => t.Status == status)
            .Select(t => MapToDto(t))
            .ToListAsync();
    }

    public async Task<IEnumerable<TaskDto>> GetTasksByPriorityAsync(Priority priority)
    {
        return await _context.Tasks
            .Where(t => t.Priority == priority)
            .Select(t => MapToDto(t))
            .ToListAsync();
    }

    public async Task<IEnumerable<TaskDto>> GetTasksByTitleAsync(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            return await GetAllTasksAsync();
        }
        return await _context.Tasks
            .Where(t => t.Title.ToLower().Contains(title.ToLower()))
            .Select(t => MapToDto(t))
            .ToListAsync();
    }

    /// <summary>
    /// Helper method to map entity to DTO
    /// In later phases, you'll learn about AutoMapper which does this automatically
    /// </summary>
    private static TaskDto MapToDto(TaskItem task)
    {
        return new TaskDto
        {
            Id = task.Id,
            Title = task.Title,
            Description = task.Description,
            Status = task.Status,
            Priority = task.Priority,
            CreatedAt = task.CreatedAt,
            UpdatedAt = task.UpdatedAt,
            CompletedAt = task.CompletedAt,
            AssignedTo = task.AssignedTo
        };
    }
}
