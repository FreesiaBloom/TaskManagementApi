using Microsoft.AspNetCore.Mvc;
using TaskManagementApi.Models;
using TaskManagementApi.Services;
using TaskStatus = TaskManagementApi.Models.TaskStatus;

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

    // DEPENDENCY INJECTION
    // The framework automatically provides ITaskService instance
    // You configured this in Program.cs (we'll create that next)
    public TasksController(ITaskService taskService)
    {
        _taskService = taskService;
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
    public async Task<ActionResult<TaskDto>> GetTaskById(int id)
    {
        var task = await _taskService.GetTaskByIdAsync(id);
        
        if (task == null)
        {
            // Returns HTTP 404 Not Found
            return NotFound(new { message = $"Task with ID {id} not found" });
        }

        return Ok(task);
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
    public async Task<ActionResult<IEnumerable<TaskDto>>> GetTasksByStatus(TaskStatus status)
    {
        // C# automatically parses the enum from string!
        // "todo" in URL becomes TaskStatus.Todo
        var tasks = await _taskService.GetTasksByStatusAsync(status);
        return Ok(tasks);
    }

    [HttpGet("priority/{priority}")]
    public async Task<ActionResult<IEnumerable<TaskDto>>> GetTasksByPriority(Priority priority)
    {
        var task = await _taskService.GetTasksByPriorityAsync(priority);
        return Ok(task);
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
        // ModelState.IsValid checks if the data is valid
        // With [ApiController], this happens automatically!
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var task = await _taskService.CreateTaskAsync(createDto);
        
        // CreatedAtAction returns HTTP 201 Created
        // It includes a Location header pointing to the new resource
        // First parameter: name of the action to get the resource
        // Second parameter: route values
        // Third parameter: the created object
        return CreatedAtAction(
            nameof(GetTaskById),      // Will create URL: /api/tasks/{id}
            new { id = task.Id },     // Route parameters
            task                       // Response body
        );
    }

    /// <summary>
    /// PUT /api/tasks/5
    /// Updates an existing task
    /// 
    /// PUT typically means "replace the entire resource"
    /// But here we're doing a partial update (PATCH style) for flexibility
    /// </summary>
    [HttpPut("{id}")]
    public async Task<ActionResult<TaskDto>> UpdateTask(int id, [FromBody] UpdateTaskDto updateDto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var task = await _taskService.UpdateTaskAsync(id, updateDto);
        
        if (task == null)
        {
            return NotFound(new { message = $"Task with ID {id} not found" });
        }

        return Ok(task);
    }

    /// <summary>
    /// DELETE /api/tasks/5
    /// Deletes a task
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteTask(int id)
    {
        var success = await _taskService.DeleteTaskAsync(id);
        
        if (!success)
        {
            return NotFound(new { message = $"Task with ID {id} not found" });
        }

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
    public async Task<ActionResult<TaskDto>> CompleteTask(int id)
    {
        var updateDto = new UpdateTaskDto
        {
            Status = TaskStatus.Done
        };

        var task = await _taskService.UpdateTaskAsync(id, updateDto);
        
        if (task == null)
        {
            return NotFound(new { message = $"Task with ID {id} not found" });
        }

        return Ok(task);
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
