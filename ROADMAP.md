# .NET Learning Roadmap - From Frontend to Mid-Level Backend

## 🎯 Your Goal
Reach mid-level .NET/C# expertise to work confidently on a Web API monorepo using CQRS pattern.

## 📅 Learning Path (4-6 Weeks)

### **Week 1: Fundamentals** (Current Phase)
**Focus:** Core concepts and basic API development

#### What You're Learning:
- ✅ Controllers and routing
- ✅ DTOs vs Entities
- ✅ Entity Framework Core basics
- ✅ Dependency Injection
- ✅ Async/await
- ✅ Basic LINQ queries

#### Practice Tasks:
1. Run the Task Management API and test all endpoints
2. Add a new endpoint: `GET /api/tasks/priority/{priority}`
3. Add a search endpoint: `GET /api/tasks/search?term=...`
4. Create a new entity (e.g., Category) and full CRUD
5. Practice LINQ queries with different filters

#### Success Criteria:
- [ ] Can create a new controller from scratch
- [ ] Understand when to use DTOs vs entities
- [ ] Can write basic LINQ queries
- [ ] Understand DI and service lifetimes
- [ ] Comfortable with async/await

---

### **Week 2: CQRS with MediatR**
**Focus:** Implementing CQRS pattern (critical for your work!)

#### What You'll Learn:
- Command Query Responsibility Segregation
- MediatR library
- Commands (Create, Update, Delete)
- Queries (Get, List, Search)
- Handlers
- Pipeline behaviors

#### New Concepts:
```csharp
// Instead of services, you'll have:
public class CreateTaskCommand : IRequest<TaskDto>
{
    public string Title { get; set; }
}

public class CreateTaskHandler : IRequestHandler<CreateTaskCommand, TaskDto>
{
    public async Task<TaskDto> Handle(CreateTaskCommand request, ...)
    {
        // Business logic here
    }
}
```

#### Practice Tasks:
1. Convert TaskService to CQRS with MediatR
2. Add validation with pipeline behavior
3. Add logging with pipeline behavior
4. Create commands for all write operations
5. Create queries for all read operations

#### Success Criteria:
- [ ] Understand why CQRS is useful
- [ ] Can create Commands and Queries
- [ ] Can write Handlers
- [ ] Understand MediatR pipeline
- [ ] Know when to use Command vs Query

---

### **Week 3: Advanced Patterns & Validation**
**Focus:** Production-ready patterns

#### What You'll Learn:
- FluentValidation for complex validation
- AutoMapper for object mapping
- Global exception handling
- Custom middleware
- Response wrappers
- Logging with Serilog

#### New Patterns:
```csharp
// Validation
public class CreateTaskValidator : AbstractValidator<CreateTaskCommand>
{
    public CreateTaskValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty()
            .MaximumLength(200);
    }
}

// Mapping
public class TaskProfile : Profile
{
    public TaskProfile()
    {
        CreateMap<TaskItem, TaskDto>();
        CreateMap<CreateTaskDto, TaskItem>();
    }
}
```

#### Practice Tasks:
1. Add FluentValidation to all commands
2. Implement AutoMapper profiles
3. Create global exception handler
4. Add request/response logging
5. Implement standardized API responses

#### Success Criteria:
- [ ] Can write complex validation rules
- [ ] Understand mapping vs manual mapping
- [ ] Can handle errors gracefully
- [ ] Understand middleware pipeline
- [ ] Can add logging to trace requests

---

### **Week 4: Authentication & Authorization**
**Focus:** Securing your API

#### What You'll Learn:
- JWT tokens
- Authentication vs Authorization
- Claims-based identity
- Role-based access control
- Policy-based authorization

#### Practice Tasks:
1. Add user registration/login
2. Generate and validate JWT tokens
3. Protect endpoints with [Authorize]
4. Implement role-based access
5. Add user context to requests

#### Success Criteria:
- [ ] Understand JWT flow
- [ ] Can implement authentication
- [ ] Can protect endpoints
- [ ] Understand claims and roles
- [ ] Can access current user in handlers

---

### **Week 5-6: Advanced Topics & Testing**
**Focus:** Professional development practices

#### What You'll Learn:
- Unit testing with xUnit
- Integration testing
- Mocking with Moq
- Repository pattern (if used)
- Performance optimization
- Caching strategies

#### Practice Tasks:
1. Write unit tests for handlers
2. Write integration tests for API
3. Test validation logic
4. Add response caching
5. Optimize database queries

#### Success Criteria:
- [ ] Can write unit tests
- [ ] Can write integration tests
- [ ] Understand test patterns
- [ ] Can identify performance issues
- [ ] Understand caching strategies

---

## 📚 Learning Resources by Week

### Week 1 Resources:
- Microsoft Learn: [ASP.NET Core fundamentals](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/)
- Microsoft Learn: [EF Core](https://learn.microsoft.com/en-us/ef/core/)
- Video: [ASP.NET Core Crash Course](https://www.youtube.com/watch?v=BfEjDD8mWYg)

### Week 2 Resources:
- [MediatR Documentation](https://github.com/jbogard/MediatR/wiki)
- Article: [CQRS Pattern Explained](https://learn.microsoft.com/en-us/azure/architecture/patterns/cqrs)
- Video: [CQRS and MediatR](https://www.youtube.com/watch?v=YzOBrVlthMk)

### Week 3 Resources:
- [FluentValidation Docs](https://docs.fluentvalidation.net/)
- [AutoMapper Docs](https://docs.automapper.org/)
- [Serilog Best Practices](https://github.com/serilog/serilog/wiki/Best-Practices)

### Week 4 Resources:
- Microsoft Learn: [JWT Authentication](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/)
- Video: [JWT in ASP.NET Core](https://www.youtube.com/watch?v=mgeuh8k3I4g)

### Week 5-6 Resources:
- Microsoft Learn: [Testing in ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/test/)
- [xUnit Documentation](https://xunit.net/)
- [Moq Documentation](https://github.com/moq/moq4)

---

## 🎓 Daily Practice Routine

### Weekday (1-2 hours):
1. **30 min:** Read documentation/watch video
2. **30-60 min:** Code exercises in your project
3. **15 min:** Review your work code and connect concepts

### Weekend (3-4 hours):
1. **1 hour:** Longer tutorials/courses
2. **2-3 hours:** Build a feature from scratch
3. **30 min:** Code review of your own work

---

## 🔍 Self-Assessment Checklist

### Mid-Level Developer Should Know:

#### Core Skills:
- [ ] Can explain the request pipeline
- [ ] Understands DI container and service lifetimes
- [ ] Can write LINQ queries efficiently
- [ ] Understands async/await and Task
- [ ] Can debug using breakpoints and logs
- [ ] Knows when to use different HTTP status codes

#### Architecture:
- [ ] Understands CQRS pattern and when to use it
- [ ] Can implement repository pattern
- [ ] Understands separation of concerns
- [ ] Can structure code in layers
- [ ] Knows SOLID principles

#### Database:
- [ ] Can write EF Core queries
- [ ] Understands migrations
- [ ] Can optimize queries (N+1 problem)
- [ ] Knows about indexes
- [ ] Understands transactions

#### API Design:
- [ ] Can design RESTful APIs
- [ ] Understands versioning
- [ ] Can handle errors properly
- [ ] Knows about rate limiting
- [ ] Can document APIs (Swagger)

#### Testing:
- [ ] Can write unit tests
- [ ] Can write integration tests
- [ ] Understands mocking
- [ ] Can test async code

#### Security:
- [ ] Understands authentication vs authorization
- [ ] Can implement JWT
- [ ] Knows about CORS
- [ ] Understands common vulnerabilities

---

## 💼 Work-Ready Checklist

Before starting your job, you should be able to:

### Day 1:
- [ ] Navigate the codebase structure
- [ ] Understand where controllers, services, handlers are
- [ ] Find and read API documentation
- [ ] Run the project locally

### Week 1:
- [ ] Make simple changes to existing endpoints
- [ ] Add basic validation
- [ ] Write LINQ queries to fetch data
- [ ] Create simple DTOs

### Week 2-3:
- [ ] Create new commands/queries
- [ ] Implement new handlers
- [ ] Add unit tests
- [ ] Review and understand existing patterns

### Month 1:
- [ ] Design and implement new features
- [ ] Optimize queries
- [ ] Suggest improvements
- [ ] Help junior developers

---

## 🚀 Accelerated Path (If You Need to Start Sooner)

If you need to be productive faster, focus on:

### Priority 1 (Week 1): Essentials
- Controllers and routing
- Basic LINQ (Where, Select, FirstOrDefault)
- Reading existing code

### Priority 2 (Week 2): CQRS
- Understanding commands vs queries
- Creating handlers
- Working with MediatR

### Priority 3 (Week 3): Patterns in Your Codebase
- Study your actual work codebase
- Identify patterns they use
- Ask senior developers questions
- Contribute small fixes

Then continue learning other topics in parallel with work.

---

## 📞 Getting Help

### When Stuck:
1. Read error messages carefully
2. Use debugger (F5 in VS Code)
3. Check official documentation
4. Search Stack Overflow
5. Ask specific questions

### Good Question Format:
```
What I'm trying to do: [goal]
What I tried: [code]
What happened: [error/behavior]
What I expected: [expected behavior]
```

---

## 🎯 Next Steps Right Now

1. ✅ **Read README.md** - Understand project structure
2. ✅ **Read CHEATSHEET.md** - Learn syntax comparisons
3. ✅ **Run the project:** `dotnet run`
4. ✅ **Open Swagger:** http://localhost:5132/swagger
5. ✅ **Test endpoints** using Thunder Client or api-requests.http
6. ✅ **Complete Week 1 practice tasks**
7. ✅ **Let me know when ready for Phase 2!**

---

Remember: You already know frontend patterns - now you're just learning the C# way of doing things. Many concepts will feel familiar!

**You've got this! 🚀**
