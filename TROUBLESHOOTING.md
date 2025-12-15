# Troubleshooting Guide - Common Issues & Solutions

## 🔥 Installation Issues

### Issue: `dotnet: command not found`
**Solution:**
1. Download .NET 9 SDK from https://dotnet.microsoft.com/download/dotnet/9.0
2. Install it
3. Restart your terminal
4. Verify: `dotnet --version`

### Issue: C# extension not working in VS Code
**Solution:**
1. Install "C# Dev Kit" extension (not just "C#")
2. Reload VS Code window (Ctrl+Shift+P → "Reload Window")
3. Wait for OmniSharp to load (check bottom right status bar)

---

## 🚀 Running the Project

### Issue: Port 5132 already in use
**Error:** `System.IO.IOException: Failed to bind to address http://127.0.0.1:5132`

**Solution:**
Change port in `Properties/launchSettings.json`:
```json
"applicationUrl": "http://localhost:5133"  // Changed from 5132
```

### Issue: Can't find Swagger page
**Problem:** Navigating to `http://localhost:5132` shows "Not Found"

**Solution:**
- Swagger is at: `http://localhost:5132/swagger`
- Or test endpoint directly: `http://localhost:5132/api/tasks`

### Issue: HTTPS redirect error
**Error:** `Failed to determine the https port for redirect`

**Solution:** This is just a warning - ignore it! Or comment out in Program.cs:
```csharp
// app.UseHttpsRedirection();
```

To trust dev certificates:
```bash
dotnet dev-certs https --trust
```

---

## 📦 Package Issues

### Issue: Package restore fails
**Error:** `Unable to find package...`

**Solution:**
```bash
dotnet restore
dotnet clean
dotnet build
```

### Issue: Can't find Microsoft.EntityFrameworkCore
**Solution:**
Make sure you're in the project directory:
```bash
cd TaskManagementApi
dotnet restore
```

---

## 💾 Database Issues

### Issue: Database connection error
**Error:** `SQLite Error 14: 'unable to open database file'`

**Solution:**
The database file will be created automatically. Make sure:
1. You have write permissions in the folder
2. Delete `tasks.db` if it exists and restart

### Issue: Table doesn't exist
**Error:** `SQLite Error 1: 'no such table: Tasks'`

**Solution:**
```bash
# Delete database and restart
rm tasks.db
dotnet run
```

The app will recreate the database on startup.

### Issue: Migration issues
**If you install EF Core tools and try migrations:**

```bash
# Remove existing database
rm tasks.db

# Create new migration
dotnet ef migrations add InitialCreate

# Apply migration
dotnet ef database update
```

---

## 🐛 Runtime Errors

### Issue: NullReferenceException
**Error:** `System.NullReferenceException: Object reference not set to an instance of an object`

**Common causes:**
1. Forgot to check if entity exists before using it
2. Forgot `await` on async method
3. Service not registered in DI

**Debug:**
```csharp
// ❌ Bad
var task = await _context.Tasks.FindAsync(id);
return task.Title;  // NullReferenceException if task is null!

// ✅ Good
var task = await _context.Tasks.FindAsync(id);
if (task == null)
    return NotFound();
return task.Title;
```

### Issue: InvalidOperationException - Service not registered
**Error:** `Unable to resolve service for type 'ITaskService'`

**Solution:**
Check Program.cs has:
```csharp
builder.Services.AddScoped<ITaskService, TaskService>();
```

### Issue: DbContext disposed error
**Error:** `System.ObjectDisposedException: Cannot access a disposed object`

**Cause:** Trying to use DbContext outside of the request scope

**Solution:** Make sure you're using dependency injection correctly and not storing DbContext in a field.

---

## 🔍 Debugging Tips

### Can't hit breakpoints
**Solution:**
1. Make sure you're running in Debug mode (F5)
2. Check that breakpoint is on an executable line
3. Verify you're using the latest build (clean and rebuild)

### Want to see what's happening
**Add logging:**
```csharp
private readonly ILogger<TasksController> _logger;

public TasksController(ITaskService taskService, ILogger<TasksController> logger)
{
    _taskService = taskService;
    _logger = logger;
}

[HttpGet]
public async Task<ActionResult> GetAllTasks()
{
    _logger.LogInformation("Getting all tasks");
    var tasks = await _taskService.GetAllTasksAsync();
    _logger.LogInformation("Found {Count} tasks", tasks.Count());
    return Ok(tasks);
}
```

Check console output for logs!

---

## 🌐 API Testing Issues

### Issue: CORS error in browser
**Error:** `Access to fetch at 'http://localhost:5132/api/tasks' from origin 'http://localhost:4200' has been blocked by CORS policy`

**Solution:**
Make sure CORS is configured in Program.cs:
```csharp
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins("http://localhost:4200", "http://localhost:3000")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// And later:
app.UseCors("AllowFrontend");
```

### Issue: 415 Unsupported Media Type
**Error:** When POSTing to API

**Solution:**
Add `Content-Type: application/json` header:
```bash
curl -X POST http://localhost:5132/api/tasks \
  -H "Content-Type: application/json" \
  -d '{"title":"Test"}'
```

### Issue: 400 Bad Request with no details
**Solution:**
Check your model matches what you're sending:
```json
// If CreateTaskDto requires Title, you must send it:
{
  "title": "My Task",  // Required!
  "priority": 1
}
```

---

## 📝 Code Issues

### Issue: Async method not returning Task
**Error:** `async method returns void`

**Solution:**
```csharp
// ❌ Wrong
public async void DoSomething() { }

// ✅ Correct
public async Task DoSomething() { }
```

### Issue: Forgot to await
**Error:** `CS4014: Because this call is not awaited, execution continues before the call is completed`

**Solution:**
```csharp
// ❌ Wrong
var result = DoSomethingAsync();

// ✅ Correct
var result = await DoSomethingAsync();
```

### Issue: LINQ query not executing
**Problem:** Query returns IQueryable but nothing happens

**Solution:**
```csharp
// ❌ Wrong - query not executed
var query = _context.Tasks.Where(t => t.Status == TaskStatus.Todo);

// ✅ Correct - execute with ToListAsync()
var tasks = await _context.Tasks
    .Where(t => t.Status == TaskStatus.Todo)
    .ToListAsync();
```

---

## 🎓 Learning Curve Issues

### "I don't understand what this code does"
**Solution:**
1. Add a breakpoint (F9)
2. Run in debug mode (F5)
3. Step through line by line (F10)
4. Inspect variables (hover over them)
5. Check the call stack

### "Too many new concepts at once"
**Solution:**
Focus on one layer at a time:
1. **Day 1-2:** Just the controller - how HTTP works
2. **Day 3-4:** Service layer - where logic goes
3. **Day 5-6:** EF Core - how to query database
4. **Day 7+:** Put it all together

### "Can't remember syntax"
**Solution:**
- Keep CHEATSHEET.md open
- Use VS Code autocomplete (Ctrl+Space)
- Look at existing code as examples
- Practice typing code, not just reading

---

## 🆘 Still Stuck?

### Before Asking for Help:
1. ✅ Read the error message completely
2. ✅ Check what file and line number
3. ✅ Google the exact error message
4. ✅ Look for similar code in the project
5. ✅ Try to explain the problem out loud

### When Asking for Help:
Provide:
- What you're trying to do
- What you tried
- The complete error message
- Relevant code snippet
- What you've already attempted

### Good Question Example:
```
I'm trying to create a new task via POST /api/tasks

My code:
[paste controller action]

Error:
System.NullReferenceException at line 45

I tried:
- Checking if _taskService is null (it's not)
- Validating the DTO (it looks correct)

What am I missing?
```

---

## 🔧 Quick Fixes Checklist

When something's not working:

- [ ] Did you run `dotnet restore`?
- [ ] Did you save all files?
- [ ] Is the app actually running? Check the terminal
- [ ] Are you testing the correct URL and port?
- [ ] Did you check the terminal for error messages?
- [ ] Did you try stopping and restarting the app?
- [ ] Did you try cleaning: `dotnet clean && dotnet build`?
- [ ] Is your JSON properly formatted?
- [ ] Did you add the service to DI in Program.cs?
- [ ] Did you forget `await` on an async method?

---

## 💡 Pro Tips

1. **Use `dotnet watch run`** instead of `dotnet run` for auto-reload
2. **Always check the terminal output** - errors show there first
3. **Swagger is your friend** - it shows you exactly what to send
4. **Use breakpoints liberally** - step through code to understand it
5. **Read error messages carefully** - they usually tell you what's wrong
6. **Check one thing at a time** - don't change multiple things at once
7. **Git commit often** - so you can roll back if something breaks

---

Remember: Everyone gets stuck. The key is learning how to unstick yourself! 🚀
