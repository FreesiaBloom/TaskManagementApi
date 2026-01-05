using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace TaskManagementApi.Validators;

/// <summary>
/// Custom action filter that formats validation errors in consistent Problem Details format
/// This runs before controller actions and handles ASP.NET Core's built-in validation errors
/// (like enum parsing, data annotations, etc.)
/// 
/// Note: FluentValidation errors are handled manually in controllers due to async validation rules,
/// but use the same ValidationProblem() method for consistent formatting
/// </summary>
public class ValidationActionFilter : IActionFilter
{
    /// <summary>
    /// This runs BEFORE your controller action executes
    /// If model validation fails, it short-circuits and returns errors
    /// </summary>
    public void OnActionExecuting(ActionExecutingContext context)
    {
        // Check if model state is valid
        // ModelState contains validation errors from FluentValidation
        if (!context.ModelState.IsValid)
        {
            // Create a Problem Details response that matches ASP.NET Core's format
            // This is the same format you get for enum validation errors
            var controller = context.Controller as ControllerBase;
            
            if (controller != null)
            {
                // Use ValidationProblem to get the standard Problem Details format
                context.Result = controller.ValidationProblem(context.ModelState);
            }
            else
            {
                // Fallback: manually create Problem Details format
                var errors = context.ModelState
                    .Where(x => x.Value?.Errors.Count > 0)
                    .ToDictionary(
                        kvp => kvp.Key,
                        kvp => kvp.Value?.Errors.Select(e => e.ErrorMessage).ToArray()
                    );

                var problemDetails = new
                {
                    type = "https://tools.ietf.org/html/rfc9110#section-15.5.1",
                    title = "One or more validation errors occurred.",
                    status = 400,
                    errors = errors,
                    traceId = context.HttpContext.TraceIdentifier
                };

                context.Result = new BadRequestObjectResult(problemDetails);
            }
        }
    }

    /// <summary>
    /// This runs AFTER your controller action executes
    /// We don't need to do anything here, but the interface requires this method
    /// </summary>
    public void OnActionExecuted(ActionExecutedContext context)
    {
        // Nothing to do here for validation
        // This could be used for logging, performance monitoring, etc.
    }
}

/*
HOW THIS WORKS:
---------------
1. User sends request to your API (e.g., GET /api/tasks/status/invalid)
2. ASP.NET Core tries to parse route parameters (enum parsing, model binding)
3. If parsing fails, ModelState contains validation errors
4. This filter checks if validation passed
5. If validation failed: Return 400 with Problem Details format, stop here
6. If validation passed: Continue to your controller action

Note: FluentValidation errors are handled manually in controllers using ValidationProblem()
to support async validation rules while maintaining the same consistent format.

EXAMPLE VALIDATION ERROR RESPONSE (Problem Details format):
{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.1",
  "title": "One or more validation errors occurred.",
  "status": 400,
  "errors": {
    "status": ["The value '5' is invalid."]
  },
  "traceId": "00-f21105745a8104d44506b206d9fc464d-ca3a7f7e3c584f5b-00"
}

All validation responses now use this consistent Problem Details format!
*/
