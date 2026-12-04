# Application Layer Documentation

## ?? Overview

The Application layer contains **business use cases and orchestration logic**. It sits between the Domain layer (business rules) and Infrastructure layer (external services).

This layer implements:
- ?? CQRS use cases (commands and queries)
- ? FluentValidation rules with pipeline behaviours
- ?? Logging pipeline behaviours
- ?? DTOs (Data Transfer Objects)
- ?? Service interfaces (implemented by Infrastructure)

**Key Principle:** Depends on Domain & Abstractions, NOT on Infrastructure implementations.

**Status:** ? Complete (Phase Two)

---

## ??? Architecture Rules

### Application Layer Dependencies

```
???????????????????????????
?   Application Layer     ?
???????????????????????????
? ? Depends On:           ?
? • Domain (entities)     ?
? • SharedKernel (ifaces) ?
? • Application (itself)  ?
???????????????????????????
? ? Does NOT Depend On:   ?
? • Infrastructure (impl) ?
? • Functions (API)       ?
? • Frameworks directly   ?
???????????????????????????
```

---

## ?? Structure

```
src/Application/
??? Abstractions/
?   ??? Authentication/
?   ?   ??? IPasswordHasher.cs
?   ?   ??? ITokenProvider.cs
?   ?   ??? IUserContext.cs
?   ??? Authorization/
?   ?   ??? IAuthorizationService.cs
?   ??? Data/
?   ?   ??? IApplicationDbContext.cs
?   ??? Messaging/
?   ?   ??? ICommand.cs
?   ?   ??? ICommandHandler.cs
?   ?   ??? IQuery.cs
?   ?   ??? IQueryHandler.cs
?   ??? Behaviours/
?       ??? ValidationBehaviour.cs
?       ??? LoggingBehaviour.cs
?
??? Users/
?   ??? Register/
?   ?   ??? RegisterUserCommand.cs
?   ?   ??? RegisterUserCommandHandler.cs
?   ?   ??? RegisterUserCommandValidator.cs
?   ??? Login/
?   ?   ??? LoginUserCommand.cs
?   ?   ??? LoginUserCommandHandler.cs
?   ?   ??? LoginUserCommandValidator.cs
?   ??? GetById/
?       ??? GetUserByIdQuery.cs
?       ??? GetUserByIdQueryHandler.cs
?
??? Recipes/
?   ??? Create/
?   ?   ??? CreateRecipeCommand.cs
?   ?   ??? CreateRecipeCommandHandler.cs
?   ?   ??? CreateRecipeCommandValidator.cs
?   ??? GetById/
?   ?   ??? GetRecipeByIdQuery.cs
?   ?   ??? GetRecipeByIdQueryHandler.cs
?   ??? GetAll/
?   ?   ??? GetAllRecipesQuery.cs
?   ?   ??? GetAllRecipesQueryHandler.cs
?   ??? GetForUser/
?   ?   ??? GetRecipesForUserIdQuery.cs
?   ?   ??? GetRecipesForUserIdQueryHandler.cs
?   ??? Update/
?   ?   ??? UpdateRecipeCommand.cs
?   ?   ??? UpdateRecipeCommandHandler.cs
?   ?   ??? UpdateRecipeValidation.cs
?   ??? Delete/
?       ??? DeleteRecipeCommand.cs
?       ??? DeleteRecipeCommandHandler.cs
?
??? Common/
?   ??? Recipes/
?   ?   ??? RecipeResponse.cs
?   ?   ??? RecipeErrors.cs
?   ??? Users/
?   ?   ??? UserResponse.cs
?   ?   ??? UserErrors.cs
?   ??? Ingredient/
?   ?   ??? IngredientDto.cs
?   ??? Authorization/
?       ??? AuthorizationErrors.cs
?
??? DependencyInjection.cs
??? InternalsVisibleTo.cs
??? Application.csproj
```

---

## ?? CQRS Pattern

The Application layer uses **Command Query Responsibility Segregation (CQRS)** with custom handler interfaces (no MediatR dependency).

### Messaging Abstractions

```csharp
// Commands (write operations)
public interface ICommand;
public interface ICommand<TResponse>;

// Command Handlers
public interface ICommandHandler<in TCommand> where TCommand : ICommand
{
    Task<Result> Handle(TCommand command, CancellationToken cancellationToken);
}
public interface ICommandHandler<in TCommand, TResponse> where TCommand : ICommand<TResponse>
{
    Task<Result<TResponse>> Handle(TCommand command, CancellationToken cancellationToken);
}

// Queries (read operations)
public interface IQuery<TResponse>;

// Query Handler
public interface IQueryHandler<in TQuery, TResponse> where TQuery : IQuery<TResponse>
{
    Task<Result<TResponse>> Handle(TQuery query, CancellationToken cancellationToken);
}
```

All handlers are registered via **Scrutor** assembly scanning in `DependencyInjection.cs`.

---

## ?? Commands (Implemented)

### User Commands

| Command | Returns | Description |
|---------|---------|-------------|
| `RegisterUserCommand(Email, Username, Password)` | `Guid` | Registers a new user, hashes password |
| `LoginUserCommand(Email, Password)` | `string` | Authenticates and returns JWT token |

### Recipe Commands

| Command | Returns | Description |
|---------|---------|-------------|
| `CreateRecipeCommand(Title, Description, Instructions, PreparationTime, CookingTime, Servings, Ingredients)` | `Guid` | Creates recipe for authenticated user |
| `UpdateRecipeCommand(RecipeId, Title?, Description?, Instructions?, Ingredients?, PreparationTime?, CookingTime?, Servings?)` | `RecipeResponse` | Partial update (owner only) |
| `DeleteRecipeCommand(RecipeId)` | `void (Result)` | Deletes recipe (owner only) |

### PATCH (Update) Semantics

The update command uses **full-replace semantics** for collections:
- Scalar fields (`Title`, `Description`, `Servings`, etc.) — only updated if provided (non-null)
- `Instructions` — if provided, replaces the entire list
- `Ingredients` — if provided, performs a merge:
  - Ingredients with an existing `Id` ? updated in place
  - Ingredients without `Id` (or `Guid.Empty`) ? added as new
  - Existing ingredients not present in the incoming list ? removed

---

## ?? Queries (Implemented)

| Query | Returns | Description |
|-------|---------|-------------|
| `GetUserByIdQuery(UserId)` | `UserResponse` | Gets user profile |
| `GetRecipeByIdQuery(RecipeId)` | `RecipeResponse` | Gets recipe with ingredients (owner only) |
| `GetAllRecipesQuery()` | `List<RecipeResponse>` | Gets all recipes (no auth check) |
| `GetRecipesForUserIdQuery(UserId)` | `List<RecipeResponse>` | Gets recipes for a specific user (owner only) |

---

## ? Validation

Validators use **FluentValidation** and are applied via a **decorator pipeline behaviour** (not MediatR pipeline).

### Implemented Validators

| Validator | Command | Rules |
|-----------|---------|-------|
| `RegisterUserCommandValidator` | `RegisterUserCommand` | Email required, Username 3-50 chars, Password min 6 chars with complexity |
| `LoginUserCommandValidator` | `LoginUserCommand` | Email and Password required |
| `CreateRecipeCommandValidator` | `CreateRecipeCommand` | Title max 100, Description max 1000, Instructions required, Servings > 0, Ingredients required with name/quantity/unit |
| `UpdateRecipeValidation` | `UpdateRecipeCommand` | Conditional rules (only validate fields when provided) |

### Validation Pipeline

```
Request ? ValidationBehaviour (FluentValidation) ? LoggingBehaviour ? Handler
```

Validation failures return `Result.Failure<T>(ValidationError)` — they do **not** throw exceptions.

---

## ?? DTOs

### RecipeResponse

```csharp
public sealed record RecipeResponse
{
    public Guid Id { get; init; }
    public string Title { get; init; }
    public string Description { get; init; }
    public List<string> Instructions { get; init; }
    public List<IngredientDto> Ingredients { get; init; }
    public TimeSpan PreparationTime { get; init; }
    public TimeSpan CookingTime { get; init; }
    public int Servings { get; init; }
}
```

### IngredientDto

```csharp
public sealed record IngredientDto
{
    public Guid Id { get; init; }
    public string Name { get; init; }
    public decimal Quantity { get; init; }
    public string Unit { get; init; }
}
```

### UserResponse

```csharp
public sealed record UserResponse
{
    public Guid Id { get; init; }
    public string Email { get; init; }
    public string Username { get; init; }
}
```

---

## ?? Authorization

Resource authorization is handled via `IAuthorizationService.EnsureOwner(Guid resourceOwnerId)`.

- Compares `IUserContext.UserId` (from JWT) against the resource owner ID
- Returns `Result.Failure(AuthorizationErrors.Unauthorized())` on mismatch
- Used in: `GetRecipeByIdQueryHandler`, `UpdateRecipeCommandHandler`, `DeleteRecipeCommandHandler`
- `GetRecipesForUserIdQueryHandler` performs its own ownership check via `IUserContext`

---

## ?? Dependency Injection

```csharp
public static IServiceCollection AddApplication(this IServiceCollection services)
{
    // Scrutor: scan and register all ICommandHandler<,> and IQueryHandler<,>
    // Scrutor: scan and register ICommandHandler<> (void-return)
    // Decorate ICommandHandler<,> with ValidationBehaviour
    // Decorate IQueryHandler<,> and ICommandHandler<,> with LoggingBehaviour
    // Register FluentValidation validators from assembly
}
```

---

## ?? Test Coverage

**57 tests** in `Application.Tests` covering:

| Test Class | Tests | Description |
|------------|-------|-------------|
| `RegisterUserCommandHandlerTests` | ? | Register success, duplicate email |
| `RegisterUserCommandValidatorTests` | ? | Validation rules |
| `LoginUserCommandHandlerTests` | ? | Login success, wrong password, user not found |
| `LoginUserCommandValidatorTests` | ? | Validation rules |
| `GetUserByIdQueryHandlerTests` | ? | Found, not found |
| `CreateRecipeCommandHandlerTests` | ? | Create success |
| `CreateRecipeCommandValidatorTests` | ? | All validation rules |
| `GetRecipeByIdQueryHandlerTests` | ? | Found, not found, unauthorized |
| `GetAllRecipesQueryHandlerTests` | ? | Returns all recipes |
| `GetRecipesForUserIdQueryHandlerTests` | ? | Success, user not found, unauthorized |
| `UpdateRecipeCommandHandlerTests` | ? | Update fields, ingredients, authorization |
| `DeleteRecipeCommandHandlerTests` | ? | Delete success, not found, unauthorized |
| `ValidationBehaviourTests` | ? | Pipeline behaviour |
| `LoggingBehaviourTests` | ? | Pipeline behaviour |
| `UserResponseTests` | ? | DTO mapping |
| `UserErrorsTests` | ? | Error definitions |

---

## ?? Application Layer Status

| Component | Status |
|-----------|--------|
| **CQRS Messaging** | ? Complete |
| **User Commands** | ? Register, Login |
| **User Queries** | ? GetById |
| **Recipe Commands** | ? Create, Update, Delete |
| **Recipe Queries** | ? GetById, GetAll, GetForUser |
| **FluentValidation** | ? 4 validators |
| **Pipeline Behaviours** | ? Validation + Logging |
| **Authorization** | ? Owner-based |
| **Tests** | ? 57/57 passing |
