using Microsoft.AspNetCore.Mvc;
using TaskManagementApi.Models;
using TaskManagementApi.Services;
using TaskManagementApi.Validators;
using FluentValidation;
using TaskStatus = TaskManagementApi.Models.TaskStatus;
using TaskPriority = TaskManagementApi.Models.Priority;

namespace TaskManagementApi.Controllers;

/// <summary>
/// CONTROLLER - This is the entry point for HTTP requests
/// Think of it like your route handlers in Express.js or controller in Angular
/// 
/// Key decorators (attributes in C#):
/// - [ApiController] - Enables automatic model validation and better error responses
/// - [Route] - Defines the URL pattern for this controller
/// - [HttpGet], [HttpPost], etc. - Maps HTTP methods to actions
/// </summary>
[ApiController]
[Route("api/[controller]")]  // This becomes: /api/tasks
public class TasksController : ControllerBase
{
    private readonly ITaskService _taskService;
    private readonly IValidator<CreateTaskDto> _createValidator;
    private readonly IValidator<UpdateTaskDto> _updateValidator;

    // DEPENDENCY INJECTION  
    // Manual validation needed for async validators with consistent Problem Details formatting
    public TasksController(ITaskService taskService, IValidator<CreateTaskDto> createValidator, IValidator<UpdateTaskDto> updateValidator)
    {
        _taskService = taskService;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
    }

    /// <summary>
    /// GET /api/tasks
    /// Returns all tasks
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<TaskDto>>> GetAllTasks()
    {
        var tasks = await _taskService.GetAllTasksAsync();
        
        // Ok() returns HTTP 200 with the data
        // ActionResult<T> allows you to return different status codes
        return Ok(tasks);
    }

    /// <summary>
    /// GET /api/tasks/5
    /// Returns a specific task by ID
    /// 
    /// [HttpGet("{id}")] means this parameter comes from the URL
    /// Similar to /api/tasks/:id in Express
    /// </summary>
    [HttpGet("{id}")]
    [ValidateIdAndTaskExistsAttribute]
    public async Task<ActionResult<TaskDto>> GetTaskById(int id)
    {
        // No need to check if task exists - ValidateIdAndTaskExistsAttribute already verified it!
        var task = await _taskService.GetTaskByIdAsync(id);
        return Ok(task); // task is guaranteed to exist
    }

    /// <summary>
    /// GET /api/tasks/status/todo
    /// Returns tasks filtered by status
    /// 
    /// Example URLs:
    /// - /api/tasks/status/todo
    /// - /api/tasks/status/inprogress
    /// - /api/tasks/status/done
    /// </summary>
    [HttpGet("status/{status}")]
    [ValidateEnumParameterAttribute(typeof(TaskStatus), "status")] 
    public async Task<ActionResult<IEnumerable<TaskDto>>> GetTasksByStatus(TaskStatus status)
    {
        // C# automatically parses the enum from string!
        // "todo" in URL becomes TaskStatus.Todo
        var tasks = await _taskService.GetTasksByStatusAsync(status);
        return Ok(tasks);
    }

    [HttpGet("priority/{priority}")]
    [ValidateEnumParameterAttribute(typeof(TaskPriority), "priority")] 
    public async Task<ActionResult<IEnumerable<TaskDto>>> GetTasksByPriority(Priority priority)
    {
        var task = await _taskService.GetTasksByPriorityAsync(priority);
        return Ok(task);
    }

    [HttpGet("search")]
    public async Task<ActionResult<IEnumerable<TaskDto>>> GetTasksByTitle(string? q = null)
    {
        var tasks = await _taskService.GetTasksByTitleAsync(q ?? string.Empty);
        return Ok(tasks);
    }

    /// <summary>
    /// POST /api/tasks
    /// Creates a new task
    /// 
    /// [FromBody] means data comes from request body (JSON)
    /// ASP.NET Core automatically deserializes JSON to CreateTaskDto
    /// It also validates the data based on data annotations (if you add them)
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<TaskDto>> CreateTask([FromBody] CreateTaskDto createDto)
    {
        // Manual async validation with consistent Problem Details format
        var validationResult = await _createValidator.ValidateAsync(createDto);
        if (!validationResult.IsValid)
        {
            // Add validation errors to ModelState and use ValidationProblem for consistent format
            foreach (var error in validationResult.Errors)
            {
                ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
            }
            // ValidationProblem returns the same Problem Details format as ValidationActionFilter
            return ValidationProblem(ModelState);
        }
        
        try
        {
            // CreatedAtAction returns HTTP 201 Created
            // It includes a Location header pointing to the new resource
            // First parameter: name of the action to get the resource
            // Second parameter: route values
            // Third parameter: the created object
            var task = await _taskService.CreateTaskAsync(createDto);
            return CreatedAtAction(
                nameof(GetTaskById),
                new { id = task.Id },
                task
            );
        }
        catch (InvalidOperationException ex)
        {
            // Convert business logic exception to proper HTTP response
            return Conflict(new { message = ex.Message });  // 409 Conflict
        }
    }

    /// <summary>
    /// PUT /api/tasks/5
    /// Updates an existing task
    /// 
    /// PUT typically means "replace the entire resource"
    /// But here we're doing a partial update (PATCH style) for flexibility
    /// </summary>
    [HttpPut("{id}")]
    [ValidateIdAndTaskExistsAttribute]
    public async Task<ActionResult<TaskDto>> UpdateTask(int id, [FromBody] UpdateTaskDto updateDto)
    {
        // Manual async validation with context and consistent Problem Details format
        var validationContext = new ValidationContext<UpdateTaskDto>(updateDto);
        validationContext.RootContextData["TaskId"] = id; // Pass task ID for business validation
        
        var validationResult = await _updateValidator.ValidateAsync(validationContext);
        if (!validationResult.IsValid)
        {
            // Add validation errors to ModelState and use ValidationProblem for consistent format
            foreach (var error in validationResult.Errors)
            {
                ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
            }
            // ValidationProblem returns the same Problem Details format as ValidationActionFilter
            return ValidationProblem(ModelState);
        }
        
        // No need to check if task exists - ValidateIdAndTaskExistsAttribute already verified it!
        var task = await _taskService.UpdateTaskAsync(id, updateDto);
        return Ok(task); // task is guaranteed to exist and be updated successfully
    }

    /// <summary>
    /// DELETE /api/tasks/5
    /// Deletes a task
    /// </summary>
    [HttpDelete("{id}")]
    [ValidateIdAndTaskExistsAttribute]
    public async Task<ActionResult> DeleteTask(int id)
    {
        // No need to check if task exists - ValidateIdAndTaskExistsAttribute already verified it!
        await _taskService.DeleteTaskAsync(id);
        
        // NoContent() returns HTTP 204 No Content
        // This is standard for successful DELETE operations
        return NoContent();
    }

    /// <summary>
    /// PATCH /api/tasks/5/complete
    /// Marks a task as complete
    /// 
    /// This is an example of a specialized endpoint for a common operation
    /// It's more semantic than PATCH /api/tasks/5 with { "status": "done" }
    /// </summary>
    [HttpPatch("{id}/complete")]
    [ValidateIdAndTaskExistsAttribute]
    public async Task<ActionResult<TaskDto>> CompleteTask(int id)
    {
        var updateDto = new UpdateTaskDto
        {
            Status = TaskStatus.Done
        };

        // No need to check if task exists - ValidateIdAndTaskExistsAttribute already verified it!
        var task = await _taskService.UpdateTaskAsync(id, updateDto);
        return Ok(task); // task is guaranteed to exist and be updated successfully
    }
}

/*
COMMON HTTP STATUS CODES YOU'LL USE:
- 200 OK: Successful GET, PUT, PATCH
- 201 Created: Successful POST
- 204 No Content: Successful DELETE
- 400 Bad Request: Invalid data from client
- 404 Not Found: Resource doesn't exist
- 500 Internal Server Error: Unhandled exception

ACTION RESULTS YOU'LL USE:
- Ok(data): Returns 200 with JSON data
- Created/CreatedAtAction: Returns 201 with JSON data and Location header
- NoContent(): Returns 204 with no body
- BadRequest(data): Returns 400 with error details
- NotFound(data): Returns 404 with error message
*/
