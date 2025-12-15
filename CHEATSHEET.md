# .NET Quick Reference - For Frontend Developers

## 🔄 JavaScript/TypeScript ↔️ C# Comparison

### Async/Await

```javascript
// JavaScript
async function getData() {
  const data = await fetch("/api");
  return data.json();
}
```

```csharp
// C#
public async Task<DataDto> GetData()
{
    var data = await _httpClient.GetAsync("/api");
    return await data.Content.ReadFromJsonAsync<DataDto>();
}
```

### Array Methods ↔️ LINQ

```javascript
// JavaScript - filter
const completed = tasks.filter((t) => t.status === "done");

// JavaScript - map
const titles = tasks.map((t) => t.title);

// JavaScript - find
const task = tasks.find((t) => t.id === 5);

// JavaScript - some
const hasHighPriority = tasks.some((t) => t.priority === "high");
```

```csharp
// C# - Where (filter)
var completed = tasks.Where(t => t.Status == TaskStatus.Done);

// C# - Select (map)
var titles = tasks.Select(t => t.Title);

// C# - FirstOrDefault (find)
var task = tasks.FirstOrDefault(t => t.Id == 5);

// C# - Any (some)
var hasHighPriority = tasks.Any(t => t.Priority == Priority.High);
```

### Promises ↔️ Task

```javascript
// JavaScript
const promise = fetch("/api");
promise.then((data) => console.log(data));
```

```csharp
// C#
Task<Data> task = GetDataAsync();
var data = await task;
Console.WriteLine(data);
```

### Class & Interface

```typescript
// TypeScript
interface IUserService {
  getUser(id: number): Promise<User>;
}

class UserService implements IUserService {
  async getUser(id: number): Promise<User> {
    // implementation
  }
}
```

```csharp
// C#
public interface IUserService
{
    Task<User> GetUserAsync(int id);
}

public class UserService : IUserService
{
    public async Task<User> GetUserAsync(int id)
    {
        // implementation
    }
}
```

## 🎯 Common Patterns

### Dependency Injection

**Angular:**

```typescript
@Injectable({ providedIn: 'root' })
export class TaskService { }

constructor(private taskService: TaskService) { }
```

**C#:**

```csharp
// Program.cs
builder.Services.AddScoped<ITaskService, TaskService>();

// Controller
public TasksController(ITaskService taskService)
{
    _taskService = taskService;
}
```

### HTTP Attributes

| HTTP Method | .NET Attribute | Express.js     |
| ----------- | -------------- | -------------- |
| GET         | `[HttpGet]`    | `app.get()`    |
| POST        | `[HttpPost]`   | `app.post()`   |
| PUT         | `[HttpPut]`    | `app.put()`    |
| DELETE      | `[HttpDelete]` | `app.delete()` |
| PATCH       | `[HttpPatch]`  | `app.patch()`  |

### Route Parameters

**Express:**

```javascript
app.get("/api/tasks/:id", (req, res) => {
  const id = req.params.id;
});
```

**C#:**

```csharp
[HttpGet("{id}")]
public async Task<ActionResult> GetTask(int id)
{
    // id is automatically parsed from URL
}
```

### Query Parameters

**Express:**

```javascript
app.get("/api/tasks", (req, res) => {
  const status = req.query.status;
});
```

**C#:**

```csharp
[HttpGet]
public async Task<ActionResult> GetTasks([FromQuery] string? status)
{
    // ?status=todo becomes status parameter
}
```

### Request Body

**Express:**

```javascript
app.post("/api/tasks", (req, res) => {
  const data = req.body;
});
```

**C#:**

```csharp
[HttpPost]
public async Task<ActionResult> CreateTask([FromBody] CreateTaskDto dto)
{
    // JSON body is automatically deserialized to dto
}
```

## 📦 Common NuGet Packages

| Package                         | Purpose               | npm equivalent     |
| ------------------------------- | --------------------- | ------------------ |
| `Swashbuckle.AspNetCore`        | API documentation     | swagger-ui-express |
| `Microsoft.EntityFrameworkCore` | ORM                   | Prisma, TypeORM    |
| `AutoMapper`                    | Object mapping        | -                  |
| `FluentValidation`              | Validation            | Joi, Yup, Zod      |
| `MediatR`                       | CQRS/Mediator pattern | -                  |
| `Serilog`                       | Logging               | Winston, Pino      |
| `xUnit`                         | Testing               | Jest, Mocha        |

## 🔑 Key C# Syntax

### Null Handling

```csharp
// Nullable types
string? name = null;              // Can be null. The ? after string makes it a nullable reference type.
                                  // The compiler will warn you if you try to use it without checking for null first
string name = "John";             // Cannot be null. The plain string (without ?) is a non-nullable reference type

// Null coalescing
string display = name ?? "Unknown";

// Null conditional
var length = name?.Length;        // This is an operator that safely accesses members when the object might be nul

// Null forgiving operator (use carefully!)
var upper = name!.ToUpper();
// What it does:
    // Suppresses compiler warnings about potential null references
    // Forces the compiler to treat name as non-null
    // Does NOT check for null at runtime - it's purely a compile-time instruction
    // You take full responsibility for ensuring it's not null
// When to use:
    // Option 1: Null conditional with fallback
    // Option 2: Explicit null check
    // Option 3: Guard clause
```

### String Interpolation

```csharp
// Similar to template literals
var name = "John";
var message = $"Hello, {name}!";
var complex = $"Result: {1 + 1}";
```

### Collection Initialization

```csharp
// List
var list = new List<string> { "a", "b", "c" };

// Dictionary
var dict = new Dictionary<string, int>
{
    ["one"] = 1,
    ["two"] = 2
};

// Array
var array = new[] { 1, 2, 3 };

### List vs Array in C#:
// Array - fixed size, faster access
string[] array = { "a", "b", "c" };        // Can't add/remove items
array[0] = "changed";                       // Can modify existing items

// List - dynamic size, more methods
var list = new List<string> { "a", "b", "c" };   // Can add/remove items
list.Add("d");                                    // Dynamic size

// Bottom line: List<T> is your go-to collection type in C# - it's like JavaScript arrays but with type safety and rich methods!

```

### Lambda Expressions

```csharp
// Similar to arrow functions
Func<int, int> square = x => x * x;
Func<int, int, int> add = (a, b) => a + b;

// Func<int, int> square = x => x * x;
// //   ↑      ↑           ↑      ↑
// //   │      │           │      └─ Function body (return x * x)
// //   │      │           └─ Parameter name
// //   │      └─ Return type (int)
// //   └─ Input parameter type (int)

// With LINQ
var result = tasks.Where(t => t.Status == TaskStatus.Done);
```

### Properties (Auto-implemented)

```csharp
// Getter and setter
public string Name { get; set; }

// Read-only
public string Name { get; }

// Init-only (set during construction)
public string Name { get; init; }

// With default value
public string Name { get; set; } = "Default";
```

## 🗄️ Entity Framework Core Basics

### DbContext

```csharp
public class AppDbContext : DbContext
{
    public DbSet<Task> Tasks { get; set; }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options) { }
}
```

### CRUD Operations

```csharp
// Create
var task = new TaskItem { Title = "New Task" };
_context.Tasks.Add(task);
await _context.SaveChangesAsync();

// Read
var task = await _context.Tasks.FindAsync(id);
var tasks = await _context.Tasks.ToListAsync();

// Update
task.Title = "Updated";
await _context.SaveChangesAsync();

// Delete
_context.Tasks.Remove(task);
await _context.SaveChangesAsync();
```

### Common LINQ Queries

```csharp
// Filter
var completed = await _context.Tasks
    .Where(t => t.Status == TaskStatus.Done)
    .ToListAsync();

// Sort
var sorted = await _context.Tasks
    .OrderBy(t => t.CreatedAt)
    .ToListAsync();

// Pagination
var page = await _context.Tasks
    .Skip(20)
    .Take(10)
    .ToListAsync();

// Count
var count = await _context.Tasks.CountAsync();

// Any/All
var hasCompleted = await _context.Tasks
    .AnyAsync(t => t.Status == TaskStatus.Done);
```

## 🎨 Action Results

```csharp
// 200 OK
return Ok(data);

// 201 Created
return CreatedAtAction(nameof(GetTask), new { id = task.Id }, task);

// 204 No Content
return NoContent();

// 400 Bad Request
return BadRequest("Invalid data");

// 404 Not Found
return NotFound();

// 500 Internal Server Error
return StatusCode(500, "Error message");
```

## ⚙️ CLI Commands

```bash
# Create new project
dotnet new webapi -n MyApi

# Run project
dotnet run

# Watch mode (auto-reload)
dotnet watch run

# Restore packages
dotnet restore

# Add package
dotnet add package PackageName

# Create migration
dotnet ef migrations add InitialCreate

# Apply migrations
dotnet ef database update

# Build project
dotnet build

# Run tests
dotnet test
```

## 🐛 Common Mistakes

### 1. Forgetting await

```csharp
// ❌ Wrong - returns Task<List<Task>>, not the data!
var tasks = GetTasksAsync();

// ✅ Correct
var tasks = await GetTasksAsync();
```

### 2. Not saving changes

```csharp
// ❌ Wrong - changes not saved to database
task.Title = "Updated";

// ✅ Correct
task.Title = "Updated";
await _context.SaveChangesAsync();
```

### 3. Using async void

```csharp
// ❌ Wrong - can't be awaited, exceptions not caught
public async void DoSomething() { }

// ✅ Correct - use Task
public async Task DoSomething() { }
```

### 4. Not using ConfigureAwait in libraries

```csharp
// ❌ In library code - can cause deadlocks
var data = await GetDataAsync();

// ✅ In library code
var data = await GetDataAsync().ConfigureAwait(false);

// Note: In ASP.NET Core, you don't need ConfigureAwait(false)
```

---

**Print this and keep it handy while coding!**
