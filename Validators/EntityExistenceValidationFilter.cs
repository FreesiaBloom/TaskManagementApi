using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.EntityFrameworkCore;
using TaskManagementApi.Data;
using TaskManagementApi.Models;

namespace TaskManagementApi.Validators;

/// <summary>
/// Generic validator for entity existence - reusable across different entities
/// This makes the pattern scalable for Users, Projects, etc.
/// </summary>
/// <typeparam name="T">The entity type to validate</typeparam>
public class ValidateEntityExistsAttribute<T> : ActionFilterAttribute where T : class
{
    private readonly string _parameterName;
    private readonly string _entityName;

    public ValidateEntityExistsAttribute(string parameterName = "id", string? entityName = null)
    {
        _parameterName = parameterName;
        _entityName = entityName ?? typeof(T).Name;
    }

    public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var dbContext = context.HttpContext.RequestServices.GetRequiredService<TaskDbContext>();
        
        if (context.ActionArguments.TryGetValue(_parameterName, out var idValue) && idValue is int id)
        {
            // Validate ID first
            if (id <= 0)
            {
                var modelStateDictionary = new ModelStateDictionary();
                modelStateDictionary.AddModelError(_parameterName, $"{_entityName} ID must be greater than 0");
                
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
            
            // Check entity existence
            var exists = await dbContext.Set<T>().AnyAsync(e => EF.Property<int>(e, "Id") == id);
            
            if (!exists)
            {
                var modelStateDictionary = new ModelStateDictionary();
                modelStateDictionary.AddModelError(_parameterName, $"{_entityName} with ID {id} does not exist");
                
                var validationProblemDetails = new ValidationProblemDetails(modelStateDictionary)
                {
                    Type = "https://tools.ietf.org/html/rfc7231#section-6.5.4",
                    Title = $"{_entityName} Not Found",
                    Status = 404,
                    Instance = context.HttpContext.Request.Path
                };
                
                context.Result = new ObjectResult(validationProblemDetails)
                {
                    StatusCode = 404
                };
                return;
            }
        }
        
        await next();
    }
}

/// <summary>
/// Note: ValidateTaskExistsAttribute already exists in TaskExistenceValidationFilter.cs
/// This generic approach can be used for future entities
/// </summary>

/// <summary>
/// For future entities - example usage:
/// [ValidateEntityExists<User>("userId", "User")]
/// [ValidateEntityExists<Project>("projectId", "Project")]
/// </summary>

/*
FUTURE USAGE EXAMPLES:
---------------------

For Tasks (current):
[ValidateTaskExistsAttribute] // or [ValidateEntityExistsAttribute<TaskItem>]
public async Task<ActionResult<TaskDto>> GetTaskById(int id) { ... }

For Users (future):
[ValidateEntityExistsAttribute<User>("userId", "User")]
public async Task<ActionResult<UserDto>> GetUserById(int userId) { ... }

For Projects (future):
[ValidateEntityExistsAttribute<Project>("projectId", "Project")]  
public async Task<ActionResult<ProjectDto>> GetProjectById(int projectId) { ... }

SCALABILITY BENEFITS:
-------------------
✅ Single validator pattern for all entities
✅ Consistent error messages across all resources  
✅ Easy to add new entities without code duplication
✅ Type-safe entity validation
*/
