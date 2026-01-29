# Application Layer Documentation

## 📋 Overview

The Application layer contains **business use cases and orchestration logic**. It sits between the Domain layer (business rules) and Infrastructure layer (external services).

This layer implements:
- 🎯 Use cases (commands and queries)
- ✅ Validation rules
- 🔄 Business workflows
- 📦 DTOs (Data Transfer Objects)
- 🎨 Mapping between entities and DTOs
- 🔌 Service interfaces (to be implemented by Infrastructure)

**Key Principle:** Depends on Domain & Abstractions, NOT on Infrastructure implementations.

---

## 🏗️ Architecture Rules

### Application Layer Dependencies

```
┌─────────────────────────┐
│   Application Layer     │
├─────────────────────────┤
│ ↓ Depends On:           │
│ • Domain (entities)     │
│ • SharedKernel (ifaces) │
│ • Application (itself)  │
├─────────────────────────┤
│ ✗ Does NOT Depend On:   │
│ • Infrastructure (impl) │
│ • Functions (API)       │
│ • Frameworks directly   │
└─────────────────────────┘
```

### Application Can Contain:
- ✅ Commands (CQRS write operations)
- ✅ Queries (CQRS read operations)
- ✅ Command/Query Handlers
- ✅ Validators
- ✅ Mappers/Profiles
- ✅ DTOs (Request/Response models)
- ✅ Service Abstractions (IEmailService, ICacheService)
- ✅ Exceptions (ValidationException, ApplicationException)
- ✅ Behaviors (Logging, Caching, Validation pipelines)

### Application Must NOT Contain:
- ❌ Infrastructure implementations (use abstractions!)
- ❌ Database context directly (use IApplicationDbContext)
- ❌ HTTP-specific code
- ❌ Framework-specific decorators

---

## 📁 Current & Planned Structure

```
src/Application/
├── Abstractions/                    # ✅ COMPLETE
│   ├── Authentication/
│   │   ├── IPasswordHasher.cs
│   │   ├── ITokenProvider.cs
│   │   └── IUserContext.cs
│   │
│   ├── Data/
│   │   ├── IApplicationDbContext.cs
│   │   ├── IUnitOfWork.cs           # (Future)
│   │   └── IRepository.cs           # (Future)
│   │
│   └── Common/
│       ├── IRequestHandler.cs       # (Future - CQRS)
│       └── INotificationHandler.cs  # (Future)
│
├── Validation/                      # (Future)
│   ├── CreateUserValidator.cs
│   ├── CreateRecipeValidator.cs
│   ├── ValidationException.cs
│   └── ValidationResult.cs
│
├── Commands/                        # (Future - CQRS)
│   ├── Users/
│   │   ├── CreateUserCommand.cs
│   │   ├── LoginUserCommand.cs
│   │   ├── UpdateUserCommand.cs
│   │   └── ChangePasswordCommand.cs
│   │
│   └── Recipes/
│       ├── CreateRecipeCommand.cs
│       ├── UpdateRecipeCommand.cs
│       └── DeleteRecipeCommand.cs
│
├── Queries/                         # (Future - CQRS)
│   ├── Users/
│   │   ├── GetUserByIdQuery.cs
│   │   └── GetAllUsersQuery.cs
│   │
│   └── Recipes/
│       ├── GetRecipeByIdQuery.cs
│       ├── GetRecipesByUserQuery.cs
│       └── GetAllRecipesQuery.cs
│
├── Handlers/                        # (Future - CQRS handlers)
│   ├── Commands/
│   │   └── CreateUserCommandHandler.cs
│   │
│   └── Queries/
│       └── GetUserByIdQueryHandler.cs
│
├── Common/
│   ├── Models/                      # DTOs
│   │   ├── Requests/
│   │   │   ├── CreateUserRequest.cs
│   │   │   ├── LoginRequest.cs
│   │   │   ├── CreateRecipeRequest.cs
│   │   │   └── AddIngredientRequest.cs
│   │   │
│   │   └── Responses/
│   │       ├── UserResponse.cs
│   │       ├── LoginResponse.cs
│   │       ├── RecipeResponse.cs
│   │       └── IngredientResponse.cs
│   │
│   ├── Exceptions/
│   │   ├── ApplicationException.cs
│   │   ├── ValidationException.cs
│   │   └── NotFoundException.cs
│   │
│   └── Behaviors/                   # (Future - Pipeline behaviors)
│       ├── LoggingBehavior.cs
│       ├── ValidationBehavior.cs
│       └── CachingBehavior.cs
│
├── Mappings/                        # (Future - AutoMapper)
│   ├── UserMappingProfile.cs
│   └── RecipeMappingProfile.cs
│
├── DependencyInjection.cs           # Service registration
└── Application.csproj
```

---

## 🎯 CQRS Pattern (Future Implementation)

The Application layer will use **Command Query Responsibility Segregation (CQRS)** pattern.

### What is CQRS?

CQRS separates **read** and **write** operations into separate models:
- **Commands** - Change data (Create, Update, Delete)
- **Queries** - Read data (Get, List, Search)

### Benefits

✅ Scalability - Scale reads and writes independently
✅ Clarity - Commands express intent clearly
✅ Testability - Easy to test individual operations
✅ Performance - Optimize each separately
✅ Flexibility - Use different models for reads/writes

---

## 📤 Commands (Future Implementation)

Commands represent **write operations** that change state.

### Command Structure

```csharp
// Request (Command)
public sealed class CreateUserCommand : ICommand<UserResponse>
{
    public string Username { get; }
    public string Email { get; }
    public string Password { get; }

    public CreateUserCommand(string username, string email, string password)
    {
        Username = username;
        Email = email;
        Password = password;
    }
}

// Handler
public sealed class CreateUserCommandHandler : ICommandHandler<CreateUserCommand, UserResponse>
{
    private readonly IApplicationDbContext _dbContext;
    private readonly IPasswordHasher _passwordHasher;

    public CreateUserCommandHandler(
        IApplicationDbContext dbContext,
        IPasswordHasher passwordHasher)
    {
        _dbContext = dbContext;
        _passwordHasher = passwordHasher;
    }

    public async Task<Result<UserResponse>> Handle(
        CreateUserCommand command,
        CancellationToken cancellationToken)
    {
        // 1. Validate input
        if (string.IsNullOrWhiteSpace(command.Username))
            return Result<UserResponse>.Failure("Username is required");

        // 2. Check if user exists
        var existingUser = await _dbContext.Users
            .FirstOrDefaultAsync(u => u.Email == command.Email, cancellationToken);

        if (existingUser is not null)
            return Result<UserResponse>.Failure("User already exists");

        // 3. Create user
        var user = new User
        {
            Id = Guid.NewGuid(),
            Username = command.Username,
            Email = command.Email,
            PasswordHash = _passwordHasher.Hash(command.Password),
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        // 4. Persist
        _dbContext.Users.Add(user);
        await _dbContext.SaveChangesAsync(cancellationToken);

        // 5. Return response
        return Result<UserResponse>.Success(new UserResponse
        {
            Id = user.Id,
            Username = user.Username,
            Email = user.Email
        });
    }
}
```

### Common Commands (Planned)

**User Commands:**
```csharp
// Authentication
CreateUserCommand              // Register new user
LoginUserCommand               // User login
ChangePasswordCommand          // Change password
RefreshTokenCommand            // Refresh JWT token

// Profile Management
UpdateUserCommand              // Update profile
DeleteUserCommand              // Delete account
```

**Recipe Commands:**
```csharp
CreateRecipeCommand            // Create new recipe
UpdateRecipeCommand            // Update recipe details
DeleteRecipeCommand            // Delete recipe
AddIngredientCommand           // Add ingredient
RemoveIngredientCommand        // Remove ingredient
UpdateIngredientCommand        // Modify ingredient
```

---

## 📥 Queries (Future Implementation)

Queries represent **read operations** that don't change state.

### Query Structure

```csharp
// Request (Query)
public sealed class GetUserByIdQuery : IQuery<UserResponse>
{
    public Guid UserId { get; }

    public GetUserByIdQuery(Guid userId)
    {
        UserId = userId;
    }
}

// Handler
public sealed class GetUserByIdQueryHandler : IQueryHandler<GetUserByIdQuery, UserResponse>
{
    private readonly IApplicationDbContext _dbContext;

    public GetUserByIdQueryHandler(IApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Result<UserResponse>> Handle(
        GetUserByIdQuery query,
        CancellationToken cancellationToken)
    {
        var user = await _dbContext.Users
            .FirstOrDefaultAsync(u => u.Id == query.UserId, cancellationToken);

        if (user is null)
            return Result<UserResponse>.Failure("User not found");

        return Result<UserResponse>.Success(new UserResponse
        {
            Id = user.Id,
            Username = user.Username,
            Email = user.Email
        });
    }
}
```

### Common Queries (Planned)

**User Queries:**
```csharp
GetUserByIdQuery               // Get user details
GetAllUsersQuery               // List all users
SearchUsersQuery               // Search users by name
```

**Recipe Queries:**
```csharp
GetRecipeByIdQuery             // Get recipe details
GetRecipesByUserQuery          // Get user's recipes
GetAllRecipesQuery             // List all recipes
SearchRecipesQuery             // Search recipes
GetRecipeIngredientsQuery      // Get recipe ingredients
```

---

## ✅ Validation (Future Implementation)

Validators ensure data integrity before persistence.

### Validator Structure

```csharp
public sealed class CreateUserValidator : AbstractValidator<CreateUserCommand>
{
    private readonly IApplicationDbContext _dbContext;

    public CreateUserValidator(IApplicationDbContext dbContext)
    {
        _dbContext = dbContext;

        RuleFor(x => x.Username)
            .NotEmpty().WithMessage("Username is required")
            .Length(3, 50).WithMessage("Username must be 3-50 characters")
            .Matches(@"^[a-zA-Z0-9_]*$").WithMessage("Username can only contain letters, numbers, and underscores")
            .MustAsync(BeUniqueUsername).WithMessage("Username already exists");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required")
            .EmailAddress().WithMessage("Invalid email format")
            .MustAsync(BeUniqueEmail).WithMessage("Email already in use");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Password is required")
            .MinimumLength(8).WithMessage("Password must be at least 8 characters")
            .Matches(@"[A-Z]").WithMessage("Password must contain uppercase letter")
            .Matches(@"[a-z]").WithMessage("Password must contain lowercase letter")
            .Matches(@"[0-9]").WithMessage("Password must contain number")
            .Matches(@"[!@#$%^&*]").WithMessage("Password must contain special character");
    }

    private async Task<bool> BeUniqueUsername(string username, CancellationToken cancellationToken)
    {
        return !await _dbContext.Users
            .AnyAsync(u => u.Username == username, cancellationToken);
    }

    private async Task<bool> BeUniqueEmail(string email, CancellationToken cancellationToken)
    {
        return !await _dbContext.Users
            .AnyAsync(u => u.Email == email, cancellationToken);
    }
}
```

### Common Validators (Planned)

```csharp
CreateUserValidator            // User registration validation
LoginValidator                 // Login validation
CreateRecipeValidator          // Recipe creation validation
AddIngredientValidator         // Ingredient validation
ChangePasswordValidator        // Password change validation
```

---

## 📦 DTOs (Data Transfer Objects)

DTOs transfer data between layers without exposing domain entities.

### Request DTOs

```csharp
// User Requests
public sealed class CreateUserRequest
{
    public string Username { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string Password { get; set; } = null!;
}

public sealed class LoginRequest
{
    public string Email { get; set; } = null!;
    public string Password { get; set; } = null!;
}

public sealed class CreateRecipeRequest
{
    public string Title { get; set; } = null!;
    public string Description { get; set; } = null!;
    public List<string> Instructions { get; set; } = [];
    public int PreparationTimeMinutes { get; set; }
    public int CookingTimeMinutes { get; set; }
    public int Servings { get; set; }
    public List<AddIngredientRequest> Ingredients { get; set; } = [];
}

public sealed class AddIngredientRequest
{
    public string Name { get; set; } = null!;
    public decimal Quantity { get; set; }
    public string Unit { get; set; } = null!;
}
```

### Response DTOs

```csharp
// User Responses
public sealed class UserResponse
{
    public Guid Id { get; set; }
    public string Username { get; set; } = null!;
    public string Email { get; set; } = null!;
    public DateTime CreatedAt { get; set; }
}

public sealed class LoginResponse
{
    public string Token { get; set; } = null!;
    public UserResponse User { get; set; } = null!;
}

public sealed class RecipeResponse
{
    public Guid Id { get; set; }
    public string Title { get; set; } = null!;
    public string Description { get; set; } = null!;
    public List<string> Instructions { get; set; } = [];
    public int PreparationTimeMinutes { get; set; }
    public int CookingTimeMinutes { get; set; }
    public int Servings { get; set; }
    public Guid CreatedByUserId { get; set; }
    public string CreatedByUsername { get; set; } = null!;
    public List<IngredientResponse> Ingredients { get; set; } = [];
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

public sealed class IngredientResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; } = null!;
    public decimal Quantity { get; set; }
    public string Unit { get; set; } = null!;
}
```

### Why DTOs?

✅ **Separation** - Don't expose domain entities to API clients
✅ **Flexibility** - Change database model without breaking API
✅ **Security** - Hide internal fields (passwordHash, etc.)
✅ **Performance** - Return only needed fields
✅ **Validation** - Validate input independently

---

## 🎨 Mapping (Future Implementation)

Maps between domain entities and DTOs using AutoMapper.

```csharp
// Mapping Profile
public sealed class UserMappingProfile : Profile
{
    public UserMappingProfile()
    {
        // Entity to DTO
        CreateMap<User, UserResponse>()
            .ReverseMap();

        CreateMap<User, LoginResponse>()
            .ForMember(dest => dest.User, opt => opt.MapFrom(src => src));

        // DTO to Entity (through command)
        CreateMap<CreateUserRequest, CreateUserCommand>();
    }
}

public sealed class RecipeMappingProfile : Profile
{
    public RecipeMappingProfile()
    {
        CreateMap<Recipe, RecipeResponse>()
            .ForMember(dest => dest.CreatedByUsername, 
                opt => opt.MapFrom(src => src.CreatedByUser!.Username))
            .ForMember(dest => dest.Ingredients, 
                opt => opt.MapFrom(src => src.Ingredients));

        CreateMap<Ingredient, IngredientResponse>();

        CreateMap<CreateRecipeRequest, CreateRecipeCommand>();
        CreateMap<AddIngredientRequest, AddIngredientCommand>();
    }
}

// Usage
var recipeDto = _mapper.Map<RecipeResponse>(recipe);
var command = _mapper.Map<CreateRecipeCommand>(request);
```

---

## 🔄 Pipeline Behaviors (Future Implementation)

Middleware-style behaviors for cross-cutting concerns.

### Logging Behavior

```csharp
public sealed class LoggingBehavior<TRequest, TResponse> 
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    private readonly ILogger<LoggingBehavior<TRequest, TResponse>> _logger;

    public LoggingBehavior(ILogger<LoggingBehavior<TRequest, TResponse>> logger)
    {
        _logger = logger;
    }

    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation($"Handling {typeof(TRequest).Name}");

        try
        {
            var response = await next();
            _logger.LogInformation($"Completed {typeof(TRequest).Name}");
            return response;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error handling {typeof(TRequest).Name}");
            throw;
        }
    }
}
```

### Validation Behavior

```csharp
public sealed class ValidationBehavior<TRequest, TResponse> 
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    private readonly IEnumerable<IValidator<TRequest>> _validators;

    public ValidationBehavior(IEnumerable<IValidator<TRequest>> validators)
    {
        _validators = validators;
    }

    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        var context = new ValidationContext<TRequest>(request);
        var results = await Task.WhenAll(
            _validators.Select(v => v.ValidateAsync(context, cancellationToken))
        );

        var failures = results
            .Where(r => r.Errors.Any())
            .SelectMany(r => r.Errors)
            .ToList();

        if (failures.Any())
            throw new ValidationException(failures);

        return await next();
    }
}
```

---

## 📋 Exception Handling

Custom exceptions for different scenarios.

```csharp
// Base Application Exception
public abstract class ApplicationException : Exception
{
    public string Code { get; }

    protected ApplicationException(string message, string code) : base(message)
    {
        Code = code;
    }
}

// Specific Exceptions
public sealed class ValidationException : ApplicationException
{
    public List<ValidationFailure> Failures { get; }

    public ValidationException(List<ValidationFailure> failures) 
        : base("Validation failed", "validation_error")
    {
        Failures = failures;
    }
}

public sealed class NotFoundException : ApplicationException
{
    public NotFoundException(string resource, object id)
        : base($"{resource} with ID {id} not found", "not_found") { }
}

public sealed class DuplicateException : ApplicationException
{
    public DuplicateException(string resource, string field)
        : base($"{resource} with this {field} already exists", "duplicate_error") { }
}

// Usage
throw new NotFoundException("User", userId);
throw new DuplicateException("User", "email");
```

---

## 🧪 Application Layer Testing

Test use cases in isolation.

### Example Command Handler Test

```csharp
public class CreateUserCommandHandlerTests
{
    private readonly Mock<IApplicationDbContext> _dbContextMock;
    private readonly Mock<IPasswordHasher> _passwordHasherMock;
    private readonly CreateUserCommandHandler _handler;

    public CreateUserCommandHandlerTests()
    {
        _dbContextMock = new Mock<IApplicationDbContext>();
        _passwordHasherMock = new Mock<IPasswordHasher>();
        _handler = new CreateUserCommandHandler(_dbContextMock.Object, _passwordHasherMock.Object);
    }

    [Fact]
    public async Task Handle_WithValidData_CreatesUser()
    {
        // Arrange
        var command = new CreateUserCommand("john_doe", "john@example.com", "Password123!");
        var users = new List<User>().AsAsyncQueryable();
        
        _dbContextMock.Setup(x => x.Users).Returns(CreateDbSetMock(users));
        _passwordHasherMock.Setup(x => x.Hash(It.IsAny<string>()))
            .Returns("hashed_password");

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        _dbContextMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_WithExistingEmail_ReturnsFail()
    {
        // Arrange
        var existingUser = new User { Email = "john@example.com" };
        var users = new List<User> { existingUser }.AsAsyncQueryable();
        var command = new CreateUserCommand("john_doe", "john@example.com", "Password123!");

        _dbContextMock.Setup(x => x.Users).Returns(CreateDbSetMock(users));

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Contains("already exists", result.Error);
    }
}
```

---

## 🎯 Best Practices

### Do's ✅
- Use dependency injection
- Keep handlers focused and single-responsibility
- Validate all inputs
- Return Result<T> for clear error handling
- Map between entities and DTOs
- Log important operations
- Use async/await for I/O
- Handle domain events (future)

### Don'ts ❌
- Don't directly expose entities from handlers
- Don't bypass validation
- Don't create infrastructure objects
- Don't mix CQRS with other patterns
- Don't return raw exceptions
- Don't ignore validation results
- Don't call handlers directly (use mediator)

---

## 🔗 Integration with Other Layers

### How Layers Interact

```csharp
// API Function (Functions layer)
public async Task<IActionResult> CreateRecipe(CreateRecipeRequest request)
{
    // Convert request to command
    var command = _mapper.Map<CreateRecipeCommand>(request);
    
    // Send through mediator (Application layer)
    var result = await _mediator.Send(command);
    
    if (!result.IsSuccess)
        return BadRequest(result.Error);
    
    return Created("...", result.Value);
}

// CreateRecipeCommandHandler (Application layer)
public async Task<Result<RecipeResponse>> Handle(CreateRecipeCommand command, ...)
{
    // Validate using validators
    var validation = await _validator.ValidateAsync(command);
    if (!validation.IsValid) throw new ValidationException(...);
    
    // Create domain entity
    var recipe = new Recipe { ... };
    
    // Use infrastructure to persist
    _dbContext.Recipes.Add(recipe);
    await _dbContext.SaveChangesAsync();
    
    // Map back to DTO
    return Result<RecipeResponse>.Success(_mapper.Map<RecipeResponse>(recipe));
}
```

---

## 📊 Application Layer Status

| Component | Status | Notes |
|-----------|--------|-------|
| **Abstractions** | ✅ Complete | All interfaces defined |
| **CQRS** | ⏳ Pending | Commands/Queries ready to implement |
| **Validators** | ⏳ Pending | Validation layer planned |
| **DTOs** | ⏳ Pending | Request/Response models |
| **Mappings** | ⏳ Pending | AutoMapper profiles |
| **Behaviors** | ⏳ Pending | Logging, validation, caching |
| **Tests** | ⏳ Pending | Application.Tests project |

---

## 🚀 Next Steps

1. **Implement CQRS**
   - Create Command/Query base interfaces
   - Implement handlers for User operations
   - Implement handlers for Recipe operations

2. **Add Validation**
   - Create validators using FluentValidation
   - Add validation behavior to pipeline
   - Test validation rules

3. **Create DTOs & Mapping**
   - Define request/response DTOs
   - Configure AutoMapper profiles
   - Update handlers to use DTOs

4. **Write Tests**
   - Create Application.Tests project
   - Test command handlers
   - Test validators
   - Test mappers

5. **Add Behaviors**
   - Implement logging behavior
   - Implement validation behavior
   - Implement caching behavior (future)

---

**Application Layer Status:** ⏳ Abstractions Complete (Ready for CQRS implementation)
