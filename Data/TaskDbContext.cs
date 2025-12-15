using Microsoft.EntityFrameworkCore;
using TaskManagementApi.Models;
using TaskStatus = TaskManagementApi.Models.TaskStatus;

namespace TaskManagementApi.Data;

/// <summary>
/// DbContext is Entity Framework's main class for database operations
/// Think of it as your database connection + ORM configuration
/// 
/// Similar to how you might use Prisma or TypeORM in Node.js,
/// but more powerful and type-safe
/// </summary>
public class TaskDbContext : DbContext
{
    // Constructor - receives configuration from dependency injection
    // You'll learn more about DI soon, but basically ASP.NET Core
    // automatically provides the DbContextOptions when creating this class
    public TaskDbContext(DbContextOptions<TaskDbContext> options) 
        : base(options)
    {
    }

    // DbSet represents a table in your database
    // You can query it like: _context.Tasks.Where(t => t.Status == TaskStatus.Todo)
    public DbSet<TaskItem> Tasks { get; set; }

    /// <summary>
    /// OnModelCreating - configure your database schema
    /// This is called when EF Core is building its model of your database
    /// </summary>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure the Tasks table
        modelBuilder.Entity<TaskItem>(entity =>
        {
            // Set the table name (optional - by default it would be "Tasks")
            entity.ToTable("Tasks");

            // Configure the primary key
            entity.HasKey(e => e.Id);

            // Configure properties
            entity.Property(e => e.Title)
                .IsRequired()           // NOT NULL in database
                .HasMaxLength(200);     // VARCHAR(200)

            entity.Property(e => e.Description)
                .HasMaxLength(1000);    // Optional field, max 1000 chars

            entity.Property(e => e.CreatedAt)
                .IsRequired();

            // Add an index on Status for faster queries
            // When you do: Tasks.Where(t => t.Status == TaskStatus.Todo)
            // This index makes it much faster
            entity.HasIndex(e => e.Status);

            // Add an index on AssignedTo for faster user task lookups
            entity.HasIndex(e => e.AssignedTo);
        });

        // Seed some initial data (optional - useful for development)
        modelBuilder.Entity<TaskItem>().HasData(
            new TaskItem
            {
                Id = 1,
                Title = "Learn .NET Controllers",
                Description = "Understand how controllers handle HTTP requests",
                Status = TaskStatus.InProgress,
                Priority = Priority.High,
                CreatedAt = DateTime.UtcNow,
                AssignedTo = "You"
            },
            new TaskItem
            {
                Id = 2,
                Title = "Understand Entity Framework",
                Description = "Learn how EF Core maps objects to database tables",
                Status = TaskStatus.Todo,
                Priority = Priority.High,
                CreatedAt = DateTime.UtcNow,
                AssignedTo = "You"
            },
            new TaskItem
            {
                Id = 3,
                Title = "Master LINQ queries",
                Description = "Practice writing LINQ expressions for data filtering",
                Status = TaskStatus.Todo,
                Priority = Priority.Medium,
                CreatedAt = DateTime.UtcNow,
                AssignedTo = "You"
            }
        );
    }
}
