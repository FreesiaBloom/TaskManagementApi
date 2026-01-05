using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.EntityFrameworkCore;
using TaskManagementApi.Data;

namespace TaskManagementApi.Validators;

/// <summary>
/// Action filter that validates task existence in the database
/// This centralizes the "task not found" logic instead of repeating it in each controller method
/// 
/// WHY USE THIS APPROACH?
/// - DRY Principle: Single place for task existence validation
/// - Consistent Error Format: All "not found" errors use the same Problem Details format
/// - Separation of Concerns: Controllers focus on business logic, not existence checks
/// - Maintainable: Changes to "not found" behavior only need to be made in one place
/// </summary>
public class ValidateTaskExistsAttribute : ActionFilterAttribute
{
    /// <summary>
    /// This runs BEFORE your controller action executes
    /// If task doesn't exist, it short-circuits and returns 404 Problem Details
    /// </summary>
    public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        // Get the TaskDbContext from dependency injection
        var dbContext = context.HttpContext.RequestServices.GetRequiredService<TaskDbContext>();
        
        // Extract the ID parameter from the route
        if (context.ActionArguments.TryGetValue("id", out var idValue) && idValue is int id)
        {
            // Check if task exists in database
            var taskExists = await dbContext.Tasks.AnyAsync(t => t.Id == id);
            
                if (!taskExists)
                {
                    // Create ValidationProblemDetails for consistent error format
                    var modelStateDictionary = new ModelStateDictionary();
                    modelStateDictionary.AddModelError("id", $"Task with ID {id} does not exist");
                    
                    var validationProblemDetails = new ValidationProblemDetails(modelStateDictionary)
                    {
                        Type = "https://tools.ietf.org/html/rfc7231#section-6.5.4",
                        Title = "Task Not Found",
                        Status = 404,
                        Instance = context.HttpContext.Request.Path
                    };
                    
                    context.Result = new ObjectResult(validationProblemDetails)
                    {
                        StatusCode = 404
                    };
                    
                    return; // Short-circuit - don't execute controller action
                }
        }
        
        // Task exists (or no ID parameter), continue to controller action
        await next();
    }
}

/// <summary>
/// Combined validator that checks both ID validity AND task existence
/// This is the most efficient approach - combines route validation + existence check
/// </summary>
public class ValidateIdAndTaskExistsAttribute : ActionFilterAttribute
{
    public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        // First, validate the ID parameter (same as ValidateIdParameterAttribute)
        if (context.ActionArguments.TryGetValue("id", out var idValue))
        {
            if (idValue is int id)
            {
                // Validate ID is positive
                if (id <= 0)
                {
                    var modelStateDictionary = new ModelStateDictionary();
                    modelStateDictionary.AddModelError("id", "ID must be greater than 0");
                    
                    var validationProblemDetails = new ValidationProblemDetails(modelStateDictionary)
                    {
                        Type = "https://tools.ietf.org/html/rfc7231#section-6.5.1",
                        Title = "One or more validation errors occurred.",
                        Status = 400,
                        Instance = context.HttpContext.Request.Path
                    };
                    
                    context.Result = new ObjectResult(validationProblemDetails)
                    {
                        StatusCode = 400
                    };
                    return;
                }

                // Validate ID is not too large
                if (id > int.MaxValue - 1000)
                {
                    var modelStateDictionary = new ModelStateDictionary();
                    modelStateDictionary.AddModelError("id", "ID value is too large");
                    
                    var validationProblemDetails = new ValidationProblemDetails(modelStateDictionary)
                    {
                        Type = "https://tools.ietf.org/html/rfc7231#section-6.5.1",
                        Title = "One or more validation errors occurred.",
                        Status = 400,
                        Instance = context.HttpContext.Request.Path
                    };
                    
                    context.Result = new ObjectResult(validationProblemDetails)
                    {
                        StatusCode = 400
                    };
                    return;
                }
                
                // Now check if task exists in database
                var dbContext = context.HttpContext.RequestServices.GetRequiredService<TaskDbContext>();
                var taskExists = await dbContext.Tasks.AnyAsync(t => t.Id == id);
                
                if (!taskExists)
                {
                    // Create ValidationProblemDetails for consistent error format
                    var modelStateDictionary = new ModelStateDictionary();
                    modelStateDictionary.AddModelError("id", $"Task with ID {id} does not exist");
                    
                    var validationProblemDetails = new ValidationProblemDetails(modelStateDictionary)
                    {
                        Type = "https://tools.ietf.org/html/rfc7231#section-6.5.4",
                        Title = "Task Not Found", 
                        Status = 404,
                        Instance = context.HttpContext.Request.Path
                    };
                    
                    context.Result = new ObjectResult(validationProblemDetails)
                    {
                        StatusCode = 404
                    };
                    
                    return; // Short-circuit
                }
            }
        }
        
        // All validations passed, continue to controller action
        await next();
    }
}

/*
USAGE EXAMPLES:
--------------

Option 1: Separate attributes (more granular control)
[ValidateIdParameterAttribute]
[ValidateTaskExistsAttribute]
public async Task<ActionResult<TaskDto>> GetTaskById(int id)
{
    // No need to check if task exists - validator already did it!
    var task = await _taskService.GetTaskByIdAsync(id);
    return Ok(task); // task is guaranteed to exist
}

Option 2: Combined attribute (more efficient, single database call)
[ValidateIdAndTaskExistsAttribute]
public async Task<ActionResult<TaskDto>> GetTaskById(int id)
{
    // ID is valid AND task exists - safe to proceed
    var task = await _taskService.GetTaskByIdAsync(id);
    return Ok(task);
}

BENEFITS:
---------
✅ DRY Principle: Single place for existence validation
✅ Consistent Errors: All endpoints return same Problem Details format
✅ Performance: Can use AnyAsync() instead of full entity retrieval
✅ Maintainable: Change validation logic in one place
✅ Clean Controllers: Focus on business logic, not validation boilerplate
*/
