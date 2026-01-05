using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

public class ValidateIdParameterAttribute : ActionFilterAttribute
{
    public override void OnActionExecuting(ActionExecutingContext context)
    {
        if (context.ActionArguments.TryGetValue("id", out var idValue)) 
        {
            if (idValue is int id) 
            {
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

                if (id > int.MaxValue - 1000) // Prevent overflow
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
            }
        }
        base.OnActionExecuting(context);
    }
}

public class ValidateEnumParameterAttribute : ActionFilterAttribute
{
    private readonly Type _enumType;
    private readonly string _parameterName;

    public ValidateEnumParameterAttribute(Type enumType, string parameterName)
    {
        _enumType = enumType;
        _parameterName = parameterName;
    }

    public override void OnActionExecuting(ActionExecutingContext context)
    {
        if (context.ActionArguments.TryGetValue(_parameterName, out var enumValue))
        {
            if (enumValue != null && !Enum.IsDefined(_enumType, enumValue))
            {
                var validValues = string.Join(", ", Enum.GetNames(_enumType));
                
                var modelStateDictionary = new ModelStateDictionary();
                modelStateDictionary.AddModelError(_parameterName, $"Invalid {_parameterName}. Valid values are: {validValues}");
                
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
        }
        base.OnActionExecuting(context);
    }
}