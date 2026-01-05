using FluentValidation;
using TaskManagementApi.Models;
using TaskManagementApi.Data;
using Microsoft.EntityFrameworkCore;
using TaskStatus = TaskManagementApi.Models.TaskStatus;

namespace TaskManagementApi.Validators;

public class CreateTaskDtoValidator : AbstractValidator<CreateTaskDto>
{
    private readonly TaskDbContext _context;

    public CreateTaskDtoValidator(TaskDbContext context)
    {
        _context = context;
        
        // Field validation rules
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Title is required")
            .MaximumLength(200).WithMessage("Title must be less than 200 characters");
            
        RuleFor(x => x.Description)
            .MaximumLength(1000).WithMessage("Description must be less than 1000 characters")
            .When(x => x.Description != null);
            
        // Business logic validation rules
        RuleFor(x => x)
            .MustAsync(async (dto, cancellation) => {
                // High priority tasks require valid assignee
                if (dto.Priority == Priority.High)
                {
                    return !string.IsNullOrEmpty(dto.AssignedTo) && dto.AssignedTo.Length >= 3;
                }
                return await Task.FromResult(true); // Ensure async operation
            })
            .WithMessage("High priority tasks require a valid assignee")
            .WithName("AssignedTo"); // This makes the error appear under AssignedTo field
            
        RuleFor(x => x.Title)
            .MustAsync(async (title, cancellation) => {
                // Check for duplicate titles
                var existingTask = await _context.Tasks
                    .FirstOrDefaultAsync(t => t.Title.ToLower() == title.ToLower() 
                                            && t.Status != TaskStatus.Done, cancellation);
                return existingTask == null;
            })
            .WithMessage("A pending task with this title already exists")
            .When(x => !string.IsNullOrEmpty(x.Title));
    }
}