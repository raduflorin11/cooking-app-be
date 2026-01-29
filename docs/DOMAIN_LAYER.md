# Domain Layer Documentation

## 📋 Overview

The Domain layer represents the **heart of the application** - it contains all business logic and core entities. This layer is **completely independent** of external frameworks and technologies.

**Key Principle:** Domain layer has **NO dependencies** on any other layer.

---

## 🏗️ Architecture Rules

### Domain Layer Must NOT Depend On:
- ❌ Infrastructure (Database, HTTP, external APIs)
- ❌ Application (Use cases, handlers)
- ❌ Presentation (Controllers, views)
- ❌ Frameworks (Entity Framework, ASP.NET)

### Domain Layer Can Contain:
- ✅ Entities (User, Recipe, Ingredient)
- ✅ Value Objects (Email, UserId)
- ✅ Domain Exceptions
- ✅ Domain Events
- ✅ Business Logic & Rules
- ✅ Enums & Constants
- ✅ Interfaces (abstractions)

---

## 📁 Current Structure

```
src/Domain/
├── Entities/
│   ├── User.cs              # ✅ Complete
│   ├── Recipe.cs            # ✅ Complete
│   └── Ingredient.cs        # ✅ Complete
│
├── Exceptions/              # (Planned)
│   └── DomainException.cs
│
├── ValueObjects/            # (Future)
│   ├── UserId.cs
│   ├── RecipeId.cs
│   └── Email.cs
│
├── Events/                  # (Future)
│   ├── IDomainEvent.cs
│   ├── UserCreatedEvent.cs
│   └── RecipeCreatedEvent.cs
│
└── Domain.csproj
```

---

## 👤 User Entity

### Overview
The `User` entity represents a registered user of the application.

### Properties

```csharp
public sealed class User
{
    public Guid Id { get; set; }
    public string Username { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string PasswordHash { get; set; } = null!;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    // Navigation property
    public List<Recipe> Recipes { get; set; } = [];
}
```

### Property Details

| Property | Type | Description | Constraints |
|----------|------|-------------|-----------|
| **Id** | Guid | Primary key | Unique |
| **Username** | string | Login username | 3-50 chars, unique |
| **Email** | string | User email | Valid format, unique |
| **PasswordHash** | string | Hashed password | Never stored as plaintext |
| **CreatedAt** | DateTime | Account creation date | UTC, immutable |
| **UpdatedAt** | DateTime | Last profile update | UTC, updated on changes |
| **Recipes** | List<Recipe> | User's recipes | Navigation property |

### Business Rules

1. **Email Uniqueness** - No two users can have the same email
2. **Username Uniqueness** - No two users can have the same username
3. **Password Security** - Always hashed, never stored in plaintext
4. **Immutable Creation** - CreatedAt cannot change once set
5. **Cascade Delete** - Deleting user deletes all their recipes

### Usage Example

```csharp
// Creating a new user
var user = new User
{
    Id = Guid.NewGuid(),
    Username = "john_doe",
    Email = "john@example.com",
    PasswordHash = "hashed_password_here", // Never plaintext!
    CreatedAt = DateTime.UtcNow,
    UpdatedAt = DateTime.UtcNow
};

// Accessing user data
string username = user.Username;
var recipes = user.Recipes; // Get all user's recipes
```

---

## 🍳 Recipe Entity

### Overview
The `Recipe` entity represents a cooking recipe created by a user.

### Properties

```csharp
public sealed class Recipe
{
    public Guid Id { get; set; }
    public string Title { get; set; } = null!;
    public string Description { get; set; } = null!;
    public List<string> Instructions { get; set; } = [];
    public TimeSpan PreparationTime { get; set; }
    public TimeSpan CookingTime { get; set; }
    public int Servings { get; set; }
    public Guid CreatedByUserId { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    // Navigation properties
    public List<Ingredient> Ingredients { get; set; } = [];
    public User? CreatedByUser { get; set; }
}
```

### Property Details

| Property | Type | Description | Constraints |
|----------|------|-------------|-----------|
| **Id** | Guid | Primary key | Unique |
| **Title** | string | Recipe name | 1-200 chars |
| **Description** | string | Recipe overview | 1-1000 chars |
| **Instructions** | List<string> | Step-by-step instructions | Not empty |
| **PreparationTime** | TimeSpan | Prep duration | ≥ 0 |
| **CookingTime** | TimeSpan | Cook duration | ≥ 0 |
| **Servings** | int | Number of servings | > 0 |
| **CreatedByUserId** | Guid | Creator's user ID | Foreign key |
| **CreatedAt** | DateTime | Creation date | UTC, immutable |
| **UpdatedAt** | DateTime | Last update date | UTC |
| **Ingredients** | List<Ingredient> | Recipe ingredients | 1+ required |
| **CreatedByUser** | User | Creator reference | Navigation |

### Business Rules

1. **Creator Required** - Every recipe must be created by a user
2. **Non-Empty Instructions** - Instructions cannot be empty
3. **Valid Times** - Preparation and cooking times must be ≥ 0
4. **Valid Servings** - Servings must be > 0
5. **Ingredients Required** - Recipe must have at least 1 ingredient
6. **Ownership** - Only creator can modify recipe (future: in Application layer)
7. **Cascade Delete** - Deleting recipe deletes all ingredients

### Calculated Properties (For Future Implementation)

```csharp
// Total cooking time
public TimeSpan TotalTime => PreparationTime + CookingTime;

// Time to cook per serving
public TimeSpan TimePerServing => TotalTime / Servings;

// Is recipe quick? (< 30 min total)
public bool IsQuickRecipe => TotalTime.TotalMinutes < 30;
```

### Usage Example

```csharp
// Creating a new recipe
var recipe = new Recipe
{
    Id = Guid.NewGuid(),
    Title = "Spaghetti Carbonara",
    Description = "Classic Italian pasta dish",
    Instructions = new List<string>
    {
        "Boil pasta water",
        "Cook spaghetti",
        "Prepare sauce",
        "Mix and serve"
    },
    PreparationTime = TimeSpan.FromMinutes(10),
    CookingTime = TimeSpan.FromMinutes(20),
    Servings = 4,
    CreatedByUserId = userId,
    CreatedAt = DateTime.UtcNow,
    UpdatedAt = DateTime.UtcNow
};

// Accessing recipe data
var totalTime = recipe.PreparationTime + recipe.CookingTime;
var creator = recipe.CreatedByUser?.Username;
var ingredientCount = recipe.Ingredients.Count;
```

---

## 🥘 Ingredient Entity

### Overview
The `Ingredient` entity represents an ingredient in a recipe.

### Properties

```csharp
public sealed class Ingredient
{
    public Guid Id { get; set; }
    public string Name { get; set; } = null!;
    public decimal Quantity { get; set; }
    public string Unit { get; set; } = null!;
    public Guid? RecipeId { get; set; }

    // Navigation property
    public Recipe? Recipe { get; set; }
}
```

### Property Details

| Property | Type | Description | Constraints |
|----------|------|-------------|-----------|
| **Id** | Guid | Primary key | Unique |
| **Name** | string | Ingredient name | 1-100 chars |
| **Quantity** | decimal | Amount needed | ≥ 0, precision 10,2 |
| **Unit** | string | Measurement unit | 1-50 chars (e.g., "cups", "tbsp") |
| **RecipeId** | Guid? | Recipe FK | Required (non-null) |
| **Recipe** | Recipe? | Recipe reference | Navigation |

### Business Rules

1. **Quantity Range** - Must be ≥ 0 and ≤ 99999.99
2. **Valid Unit** - Unit must be standard measurement (cups, tbsp, grams, etc.)
3. **Recipe Required** - Every ingredient must belong to a recipe
4. **Deletion** - Deleting ingredient removes it from recipe

### Common Units

```csharp
// Standard measurement units
public static class MeasurementUnits
{
    public const string Cup = "cup";
    public const string Tablespoon = "tbsp";
    public const string Teaspoon = "tsp";
    public const string Gram = "g";
    public const string Kilogram = "kg";
    public const string Milliliter = "ml";
    public const string Liter = "l";
    public const string Ounce = "oz";
    public const string Pound = "lb";
    public const string Piece = "piece";
}
```

### Usage Example

```csharp
// Creating ingredients
var ingredients = new List<Ingredient>
{
    new()
    {
        Id = Guid.NewGuid(),
        Name = "Pasta",
        Quantity = 1,
        Unit = "lb",
        RecipeId = recipeId
    },
    new()
    {
        Id = Guid.NewGuid(),
        Name = "Olive oil",
        Quantity = 3,
        Unit = "tbsp",
        RecipeId = recipeId
    },
    new()
    {
        Id = Guid.NewGuid(),
        Name = "Garlic",
        Quantity = 4,
        Unit = "cloves",
        RecipeId = recipeId
    }
};

// Accessing ingredient data
foreach (var ingredient in recipe.Ingredients)
{
    Console.WriteLine($"{ingredient.Quantity} {ingredient.Unit} {ingredient.Name}");
}
// Output:
// 1 lb Pasta
// 3 tbsp Olive oil
// 4 cloves Garlic
```

---

## 🔗 Entity Relationships

### Relationship Diagram

```
User (1) ──────► (Many) Recipe ──────► (Many) Ingredient
├─ Id                   ├─ Id                   ├─ Id
├─ Username             ├─ Title                ├─ Name
├─ Email                ├─ CreatedByUserId (FK)├─ Quantity
├─ PasswordHash         └─ Ingredients (Nav)    └─ Unit
└─ Recipes (Nav)
```

### Relationship Details

| Relationship | Type | Behavior | Notes |
|--------------|------|----------|-------|
| **User → Recipe** | 1-to-Many | Cascade delete | User deletion removes all recipes |
| **Recipe → Ingredient** | 1-to-Many | Cascade delete | Recipe deletion removes all ingredients |
| **User ← Recipe** | Many-to-1 | Required | Every recipe needs a creator |
| **Recipe ← Ingredient** | Many-to-1 | Required | Every ingredient needs a recipe |

---

## 🔮 Future Enhancements: Value Objects

Value Objects represent immutable, meaningful concepts in your domain.

### Example: Email Value Object

```csharp
public sealed class Email : IEquatable<Email>
{
    private Email(string value) => Value = value;

    public string Value { get; }

    // Factory method with validation
    public static Result<Email> Create(string email)
    {
        if (string.IsNullOrWhiteSpace(email) || !email.Contains("@"))
            return Result<Email>.Failure("Invalid email format");

        return Result<Email>.Success(new Email(email));
    }

    public override bool Equals(object? obj) =>
        obj is Email email && Value == email.Value;

    public override int GetHashCode() => Value.GetHashCode();
}

// Usage:
var email = Email.Create("user@example.com");
if (email.IsSuccess)
{
    user.Email = email.Value.Value;
}
```

### Example: UserId Value Object

```csharp
public sealed class UserId : IEquatable<UserId>
{
    public Guid Value { get; }

    public UserId(Guid value) => Value = value;

    public static UserId New() => new(Guid.NewGuid());

    public override bool Equals(object? obj) =>
        obj is UserId userId && Value == userId.Value;

    public override int GetHashCode() => Value.GetHashCode();
}
```

---

## 🎯 Future Enhancements: Domain Events

Domain events notify other parts of the system when important business events occur.

### Example: User Created Event

```csharp
public sealed class UserCreatedEvent : IDomainEvent
{
    public Guid EventId { get; }
    public DateTime OccurredAt { get; }
    public Guid UserId { get; }
    public string Email { get; }
    public string Username { get; }

    public UserCreatedEvent(Guid userId, string email, string username)
    {
        EventId = Guid.NewGuid();
        OccurredAt = DateTime.UtcNow;
        UserId = userId;
        Email = email;
        Username = username;
    }
}

// In User entity:
public class User
{
    private List<IDomainEvent> _events = [];
    public IReadOnlyCollection<IDomainEvent> GetDomainEvents() => _events.AsReadOnly();

    public static User Create(string username, string email, string passwordHash)
    {
        var user = new User { ... };
        user._events.Add(new UserCreatedEvent(user.Id, email, username));
        return user;
    }
}
```

---

## 🛡️ Future Enhancements: Domain Exceptions

Custom exceptions for domain-specific errors.

### Example: Invalid Password Exception

```csharp
public sealed class InvalidPasswordException : DomainException
{
    public InvalidPasswordException()
        : base("The provided password is invalid.", "invalid_password")
    {
    }
}

// Usage:
public class User
{
    public void ChangePassword(string currentPassword, string newPassword, 
        IPasswordHasher hasher)
    {
        if (!hasher.Verify(currentPassword, PasswordHash))
            throw new InvalidPasswordException();

        PasswordHash = hasher.Hash(newPassword);
    }
}
```

---

## 📊 Entity Validation Rules

### User Entity Validation

| Field | Rules | Example |
|-------|-------|---------|
| **Username** | 3-50 chars, alphanumeric + underscore | `john_doe` |
| **Email** | Valid email format, unique | `john@example.com` |
| **PasswordHash** | 500+ chars (hashed) | `ABC123...XYZ` |

### Recipe Entity Validation

| Field | Rules | Example |
|-------|-------|---------|
| **Title** | 1-200 chars, non-empty | `Spaghetti Carbonara` |
| **Description** | 1-1000 chars | `Classic Italian pasta` |
| **Instructions** | Non-empty list | `["Boil water", "Add pasta"]` |
| **PreparationTime** | ≥ 0 minutes | `10 minutes` |
| **CookingTime** | ≥ 0 minutes | `20 minutes` |
| **Servings** | > 0 | `4` |

### Ingredient Entity Validation

| Field | Rules | Example |
|-------|-------|---------|
| **Name** | 1-100 chars, non-empty | `Pasta` |
| **Quantity** | 0.00-99999.99 | `1.50` |
| **Unit** | Valid measurement | `cup`, `tbsp`, `g` |

---

## 🧪 Testing Domain Layer

Domain layer should have comprehensive unit tests.

### Example Test Structure

```csharp
public class UserTests
{
    [Fact]
    public void Create_WithValidData_CreatesUser()
    {
        // Arrange
        string username = "john_doe";
        string email = "john@example.com";
        
        // Act
        var user = new User
        {
            Id = Guid.NewGuid(),
            Username = username,
            Email = email,
            PasswordHash = "hash",
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        // Assert
        Assert.Equal(username, user.Username);
        Assert.Equal(email, user.Email);
    }

    [Fact]
    public void User_WithoutEmail_ThrowsException()
    {
        // Arrange & Act & Assert
        var user = new User { Email = "" };
        // Validation happens at Application/Infrastructure layer
    }
}
```

---

## 🎯 Best Practices

### Do's ✅
- Keep entities simple and focused
- Express business rules in entities
- Use sealed classes to prevent inheritance
- Initialize collections with `[]` or `.Clear()`
- Use `null!` for non-nullable properties
- Keep navigation properties simple

### Don'ts ❌
- Don't add database-specific code
- Don't reference Infrastructure/Application layers
- Don't use complex LINQ queries in entities
- Don't expose internal state unnecessarily
- Don't mix concerns (validation in constructors)

---

## 📚 Design Patterns Used

### 1. **Entity Pattern**
Plain domain objects representing business concepts.

```csharp
public sealed class User
{
    public Guid Id { get; set; }
    public string Email { get; set; } = null!;
}
```

### 2. **Value Object Pattern** (Future)
Immutable objects representing values.

```csharp
public sealed class Email : IEquatable<Email>
{
    public string Value { get; }
}
```

### 3. **Aggregate Pattern** (Future)
Groups related entities (User aggregate root with Recipes).

### 4. **Domain Event Pattern** (Future)
Publishes significant business events.

```csharp
user._events.Add(new UserCreatedEvent(...));
```

---

## 🔄 Domain-Driven Design (DDD) Principles

The Domain layer follows DDD principles:

- **Ubiquitous Language** - Use business terms (User, Recipe, Ingredient)
- **Bounded Context** - Clear boundaries of the cooking domain
- **Aggregates** - User is root aggregate with Recipes as part
- **Repository Pattern** (Future) - Abstract data access
- **Domain Events** (Future) - Publish business events

---

## 📖 Next Steps

1. **Add Domain Exceptions**
   - Create custom exceptions for domain rules
   - Example: `InvalidPasswordException`, `RecipeNotFoundException`

2. **Implement Value Objects**
   - Email validation
   - UserId strongtyping
   - Ingredient unit validation

3. **Add Domain Events**
   - UserCreatedEvent
   - RecipeCreatedEvent
   - RecipeDeletedEvent

4. **Write Domain Tests**
   - Entity creation tests
   - Relationship tests
   - Validation tests

---

**Domain Layer Status:** ✅ Core Entities Complete (Ready for enhancement)
