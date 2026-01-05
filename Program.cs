using Microsoft.EntityFrameworkCore;
using TaskManagementApi.Data;
using TaskManagementApi.Services;
using TaskManagementApi.Validators;
using TaskManagementApi.Models;
using FluentValidation;
using FluentValidation.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// ==========================================
// CONFIGURE SERVICES (Dependency Injection)
// ==========================================
// This is like configuring providers in Angular or setting up your container in Node.js
// Everything you add here will be available through dependency injection

// Add Controllers with global ValidationActionFilter for consistent error formatting
builder.Services.AddControllers(options =>
{
    // This applies ValidationActionFilter to all controller actions
    // It will automatically return Problem Details format for all validation errors
    options.Filters.Add<ValidationActionFilter>();
});

// Add FluentValidation - validators are injected for manual validation in controllers  
builder.Services.AddValidatorsFromAssemblyContaining<CreateTaskDtoValidator>();
// Note: No AddFluentValidationAutoValidation() - we use manual validation to support async rules
// ValidationActionFilter handles consistent Problem Details formatting for all validation errors

// Add Swagger/OpenAPI for API documentation
// Swagger generates interactive API docs at /swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configure Database
// We're using SQLite for simplicity (single file database, no server needed)
// In production, you'd use SQL Server, PostgreSQL, etc.
builder.Services.AddDbContext<TaskDbContext>(options =>
{
    // Connection string points to a file: tasks.db
    options.UseSqlite("Data Source=tasks.db");
});

// Register Services for Dependency Injection
// AddScoped means: create one instance per HTTP request
// When a controller needs ITaskService, the framework creates/provides TaskService
builder.Services.AddScoped<ITaskService, TaskService>();

// Configure CORS (if you want to call this API from a frontend)
// This allows requests from your Angular/React app running on different port
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins("http://localhost:4200", "http://localhost:3000") // Angular & React default ports
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// ==========================================
// BUILD THE APPLICATION
// ==========================================
var app = builder.Build();

// ==========================================
// APPLY MIGRATIONS AND SEED DATABASE
// ==========================================
// This ensures the database is created and up-to-date when the app starts
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<TaskDbContext>();
    
    // Create database and apply migrations
    db.Database.EnsureCreated();
    
    // In production, you'd use:
    // db.Database.Migrate();
}

// ==========================================
// CONFIGURE MIDDLEWARE PIPELINE
// ==========================================
// Middleware processes HTTP requests in order
// Think of this as Express middleware or Angular interceptors

// Enable Swagger in Development
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Redirect HTTP to HTTPS (disabled for development)
// app.UseHttpsRedirection();

// Enable CORS
app.UseCors("AllowFrontend");

// Enable Authorization (we'll add this later)
app.UseAuthorization();

// Map Controllers to routes
app.MapControllers();

// ==========================================
// RUN THE APPLICATION
// ==========================================
app.Run();

/*
DEPENDENCY INJECTION LIFETIMES:
------------------------------
- Transient: New instance every time it's requested
  Example: Lightweight stateless services
  
- Scoped: One instance per HTTP request
  Example: DbContext, Services that hold request-specific data
  Most common for your services!
  
- Singleton: Single instance for the application lifetime
  Example: Configuration, Caching services
  Be careful with these - they can cause memory leaks or concurrency issues

MIDDLEWARE ORDER MATTERS:
------------------------
The order you call app.Use* methods determines the order middleware runs.
Typical order:
1. Exception handling
2. HTTPS redirection
3. Static files
4. CORS
5. Authentication
6. Authorization
7. Your controllers

KEY CONCEPTS TO UNDERSTAND:
--------------------------
1. Dependency Injection (DI): Framework provides dependencies automatically
2. Service Lifetimes: When services are created/destroyed
3. Middleware Pipeline: Chain of components that process requests
4. Configuration: Reading from appsettings.json and environment variables
*/
