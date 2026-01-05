using FluentValidation;
using TaskManagementApi.Models;
using TaskManagementApi.Data;
using Microsoft.EntityFrameworkCore;
using TaskStatus = TaskManagementApi.Models.TaskStatus;

namespace TaskManagementApi.Validators;

public class UpdateTaskDtoValidator : AbstractValidator<UpdateTaskDto>
{
    private readonly TaskDbContext _context;

    public UpdateTaskDtoValidator(TaskDbContext context)
    {
        _context = context;
        
        // Field validation rules
        RuleFor(x => x.Title)
            .MaximumLength(200).WithMessage("Title must be less than 200 characters")
            .When(x => x.Title != null);
            
        RuleFor(x => x.Description)
            .MaximumLength(1000).WithMessage("Description must be less than 1000 characters")
            .When(x => x.Description != null);
            
        // Business logic validation - requires task ID in ValidationContext
        RuleFor(x => x)
            .MustAsync(async (rootObject, dto, context, cancellation) => {
                // Get task ID from ValidationContext
                var taskId = GetTaskIdFromContext(context);
                if (taskId == 0) return true; // Skip validation if no ID provided
                
                var existingTask = await _context.Tasks.FindAsync(taskId);
                if (existingTask == null) return true; // Task doesn't exist, let controller handle
                
                // Calculate final state after update
                var finalPriority = dto.Priority ?? existingTask.Priority;
                var finalAssignedTo = dto.AssignedTo ?? existingTask.AssignedTo;
                
                // High priority tasks require valid assignee
                if (finalPriority == Priority.High)
                {
                    return !string.IsNullOrEmpty(finalAssignedTo) && finalAssignedTo.Length >= 3;
                }
                return true;
            })
            .WithMessage("High priority tasks require a valid assignee")
            .WithName("AssignedTo");
            
        RuleFor(x => x.Title)
            .MustAsync(async (dto, title, context, cancellation) => {
                if (string.IsNullOrEmpty(title)) return true; // Skip if title not being updated
                
                var taskId = GetTaskIdFromContext(context);
                if (taskId == 0) return true;
                
                // Check for duplicate titles (excluding current task)
                var existingTask = await _context.Tasks
                    .FirstOrDefaultAsync(t => t.Id != taskId && 
                                            t.Title.ToLower() == title.ToLower() && 
                                            t.Status != TaskStatus.Done, cancellation);
                return existingTask == null;
            })
            .WithMessage("A pending task with this title already exists")
            .When(x => x.Title != null);
    }
    
    private int GetTaskIdFromContext(ValidationContext<UpdateTaskDto> context)
    {
        // This will be set by the controller using ValidationContext
        if (context.RootContextData.TryGetValue("TaskId", out var taskIdObj) && 
            int.TryParse(taskIdObj?.ToString(), out var id))
        {
            return id;
        }
        return 0;
    }
}