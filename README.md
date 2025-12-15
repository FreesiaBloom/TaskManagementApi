# Task Management API - .NET Learning Project

Welcome to your .NET learning journey! This project is designed to teach you the fundamentals of .NET Web API development with practical, real-world patterns.

## 🎯 What You'll Learn

### Phase 1 (Current) - Fundamentals
- ✅ **Controllers**: Handle HTTP requests and responses
- ✅ **Models & DTOs**: Separate domain entities from API contracts
- ✅ **Entity Framework Core**: Database access and ORM
- ✅ **Dependency Injection**: How .NET provides services to your code
- ✅ **Async/Await**: C#'s approach to asynchronous programming
- ✅ **LINQ**: Query data like SQL but type-safe
- ✅ **Service Layer**: Separate business logic from HTTP layer

### Coming Soon
- **Phase 2**: CQRS with MediatR
- **Phase 3**: Validation, error handling, logging
- **Phase 4**: Authentication & Authorization
- **Phase 5**: Testing (unit & integration)

## 🚀 Getting Started

### Prerequisites
- .NET 9 SDK installed
- VS Code with C# Dev Kit extension
- SQLite (comes with .NET)

### Running the Project

1. **Navigate to project folder:**
   ```bash
   cd TaskManagementApi
   ```

2. **Restore packages:**
   ```bash
   dotnet restore
   ```

3. **Run the application:**
   ```bash
   dotnet run
   ```

4. **Open Swagger UI:**
   - Go to: `http://localhost:5132/swagger`
   - This gives you interactive API documentation

### Project Structure

```
TaskManagementApi/
├── Controllers/
│   └── TasksController.cs       # HTTP endpoints (routes)
├── Models/
│   ├── TaskItem.cs              # Database entity
│   └── TaskDtos.cs              # API request/response models
├── Services/
│   └── TaskService.cs           # Business logic
├── Data/
│   └── TaskDbContext.cs         # Database configuration
├── Program.cs                    # Application setup & DI
└── appsettings.json             # Configuration
```

## 📚 Key Concepts Explained

### 1. Controllers
Controllers handle HTTP requests. Each method (action) responds to a specific route:

```csharp
[HttpGet]                          // GET /api/tasks
public async Task<ActionResult> GetAllTasks()

[HttpGet("{id}")]                  // GET /api/tasks/5
public async Task<ActionResult> GetTaskById(int id)

[HttpPost]                         // POST /api/tasks
public async Task<ActionResult> CreateTask([FromBody] CreateTaskDto dto)
```

**Compare to Express.js:**
```javascript
app.get('/api/tasks', async (req, res) => {})
app.get('/api/tasks/:id', async (req, res) => {})
app.post('/api/tasks', async (req, res) => {})
```

### 2. DTOs (Data Transfer Objects)
DTOs define the shape of data for your API. They're separate from database entities.

**Why separate?**
- Your database might change, but API contracts should be stable
- Don't expose internal fields (like passwords, internal IDs)
- Different validation rules for create vs update
- Add computed fields without changing the database

This is like TypeScript interfaces in your frontend!

### 3. Entity Framework Core
EF Core is an ORM - it maps C# objects to database tables.

```csharp
// LINQ query (similar to SQL)
var tasks = await _context.Tasks
    .Where(t => t.Status == TaskStatus.Todo)
    .OrderBy(t => t.CreatedAt)
    .ToListAsync();

// Similar to SQL:
// SELECT * FROM Tasks WHERE Status = 0 ORDER BY CreatedAt
```

**Compare to JavaScript:**
```javascript
const tasks = await prisma.task.findMany({
  where: { status: 'TODO' },
  orderBy: { createdAt: 'asc' }
});
```

### 4. Dependency Injection
The framework automatically provides dependencies to your classes.

```csharp
// Register in Program.cs:
builder.Services.AddScoped<ITaskService, TaskService>();

// Use in Controller:
public TasksController(ITaskService taskService)
{
    _taskService = taskService;  // Framework provides this!
}
```

**Compare to Angular:**
```typescript
@Injectable({ providedIn: 'root' })
export class TaskService { }

constructor(private taskService: TaskService) { }
```

### 5. Async/Await
C#'s async/await works like JavaScript's:

```csharp
// C#
public async Task<TaskDto> GetTaskAsync(int id)
{
    var task = await _context.Tasks.FindAsync(id);
    return MapToDto(task);
}
```

```javascript
// JavaScript
async function getTask(id) {
    const task = await db.tasks.find(id);
    return mapToDto(task);
}
```

## 🔥 Try These Exercises

### Exercise 1: Add a new endpoint
Add a `GET /api/tasks/priority/{priority}` endpoint that returns tasks by priority.

**Hints:**
1. Add a method in `ITaskService` and `TaskService`
2. Add a method in `TasksController` with `[HttpGet("priority/{priority}")]`
3. Use LINQ: `.Where(t => t.Priority == priority)`

### Exercise 2: Add validation
Install FluentValidation and add validation rules:
- Title is required and max 200 characters
- Description max 1000 characters

```bash
dotnet add package FluentValidation.AspNetCore
```

### Exercise 3: Add search
Add a `GET /api/tasks/search?term=...` endpoint that searches in title and description.

**Hint:** Use LINQ with `.Contains()`:
```csharp
.Where(t => t.Title.Contains(searchTerm) || 
            t.Description.Contains(searchTerm))
```

## 🐛 Testing Your API

### Using Thunder Client (VS Code)
1. Install Thunder Client extension
2. Click the Thunder icon in sidebar
3. Create a new request:
   - **GET** `http://localhost:5132/api/tasks`
   - **POST** `http://localhost:5132/api/tasks`
     ```json
     {
       "title": "My new task",
       "description": "Learning .NET!",
       "priority": 2
     }
     ```

### Using curl
```bash
# Get all tasks
curl http://localhost:5132/api/tasks

# Create a task
curl -X POST http://localhost:5132/api/tasks \
  -H "Content-Type: application/json" \
  -d '{"title":"Learn LINQ","priority":1}'

# Update a task
curl -X PUT http://localhost:5132/api/tasks/1 \
  -H "Content-Type: application/json" \
  -d '{"status":2}'

# Delete a task
curl -X DELETE http://localhost:5132/api/tasks/1
```

## 🎓 Learning Resources

### Official Microsoft Docs
- [ASP.NET Core fundamentals](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/)
- [Entity Framework Core](https://learn.microsoft.com/en-us/ef/core/)
- [Dependency Injection](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/dependency-injection)

### LINQ Practice
- [101 LINQ Samples](https://learn.microsoft.com/en-us/samples/dotnet/try-samples/101-linq-samples/)

## 📝 Common Patterns

### Repository Pattern (Alternative)
Your work uses "repository pattern with CQRS". We'll add CQRS in Phase 2, but here's what a repository looks like:

```csharp
public interface ITaskRepository
{
    Task<IEnumerable<TaskItem>> GetAllAsync();
    Task<TaskItem?> GetByIdAsync(int id);
    Task<TaskItem> AddAsync(TaskItem task);
    Task UpdateAsync(TaskItem task);
    Task DeleteAsync(int id);
}
```

Right now, your service talks directly to DbContext. With repository pattern, there's an extra layer.

### CQRS Preview
CQRS separates reads (Queries) from writes (Commands):
- **Commands**: CreateTaskCommand, UpdateTaskCommand, DeleteTaskCommand
- **Queries**: GetAllTasksQuery, GetTaskByIdQuery

We'll implement this with MediatR in Phase 2!

## 🔍 Next Steps

1. **Run the project** and explore Swagger UI
2. **Try all the endpoints** with Thunder Client
3. **Complete the exercises** above
4. **Read the code comments** - they explain everything!
5. **Experiment**: Break things, fix them, learn!

When you're comfortable with Phase 1, let me know and we'll move to CQRS with MediatR!

## 💡 Tips

- **Use Swagger**: It shows you exactly what data each endpoint expects
- **Check the logs**: VS Code terminal shows all HTTP requests
- **Explore the database**: Use DB Browser for SQLite to see your data
- **Ask questions**: When something is unclear, ask!

## 🚨 Common Issues

### Port already in use
If port 5132 is taken, change it in `Properties/launchSettings.json`

### Database errors
Delete `tasks.db` and restart - it will recreate the database

### Package restore fails
Run `dotnet restore` manually

---

**Ready to start?** Run `dotnet run` and open `http://localhost:5132/swagger`!
