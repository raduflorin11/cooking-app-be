# Cooking App Backend - Project Documentation

## 📋 Table of Contents

- [Overview](#overview)
- [Architecture](#architecture)
- [Project Structure](#project-structure)
- [Technology Stack](#technology-stack)
- [Getting Started](#getting-started)
- [API Endpoints](#api-endpoints)
- [Authentication & Security](#authentication--security)
- [Database Setup](#database-setup)
- [Testing](#testing)
- [Development Workflow](#development-workflow)

---

## 🎯 Overview

**Cooking App Backend** is a clean architecture-based .NET 10 Azure Functions application for managing recipes, ingredients, and user authentication. The project follows SOLID principles and implements proper separation of concerns across multiple layers.

**Key Features:**
- ✅ Azure Functions Isolated Worker (HTTP-triggered)
- ✅ User authentication with JWT tokens
- ✅ Full recipe CRUD (Create, Read, Update, Delete)
- ✅ Secure password hashing (PBKDF2-SHA512)
- ✅ OpenAPI/Swagger documentation
- ✅ JWT authentication middleware with `[RequireAuth]` attribute
- ✅ Resource-based authorization (`IAuthorizationService`)
- ✅ CQRS pattern with FluentValidation pipeline behaviours
- ✅ Comprehensive unit test coverage (150 tests)
- ✅ Clean architecture pattern

**Status:** Phase Two Complete ✅

---

## 🏗️ Architecture

### Layered Architecture

```
┌─────────────────────────────────────────────────────────────┐
│                    Functions Layer                          │
│           (Azure Functions, Middleware, OpenAPI)            │
└─────────────────────────────────────────────────────────────┘
                           ↓
┌─────────────────────────────────────────────────────────────┐
│                  Application Layer                          │
│    (Commands, Queries, Handlers, Validators, Behaviours)    │
└─────────────────────────────────────────────────────────────┘
                           ↓
┌─────────────────────────────────────────────────────────────┐
│                  Domain Layer                               │
│           (Entities, Business Logic)                        │
└─────────────────────────────────────────────────────────────┘
                           ↓
┌─────────────────────────────────────────────────────────────┐
│               Infrastructure Layer                          │
│   (Database, Authentication, External Services)             │
└─────────────────────────────────────────────────────────────┘
                           ↓
┌─────────────────────────────────────────────────────────────┐
│                  SharedKernel                               │
│       (Result pattern, Error types, Interfaces)             │
└─────────────────────────────────────────────────────────────┘
```

### Middleware Pipeline (Functions Layer)

```
Request → JwtAuthentication ([RequireAuth] check) → RequestContextLogging → ExceptionHandling → Function
```

### SOLID Principles Applied

- **S**ingle Responsibility: Each class has one reason to change
- **O**pen/Closed: Open for extension, closed for modification
- **L**iskov Substitution: Derived classes can substitute base classes
- **I**nterface Segregation: Interfaces are specific to client needs
- **D**ependency Inversion: Depend on abstractions, not concretions

---

## 📁 Project Structure

```
cooking-app-be/
├── src/
│   ├── Domain/                          # Core business entities
│   │   └── Entities/
│   │       ├── User.cs
│   │       ├── Recipe.cs
│   │       └── Ingredient.cs
│   │
│   ├── Application/                     # Business logic (CQRS)
│   │   ├── Abstractions/
│   │   │   ├── Authentication/
│   │   │   ├── Authorization/          # IAuthorizationService
│   │   │   ├── Data/
│   │   │   ├── Messaging/              # ICommand, IQuery handlers
│   │   │   └── Behaviours/             # Validation, Logging
│   │   ├── Users/
│   │   │   ├── Register/
│   │   │   ├── Login/
│   │   │   └── GetById/
│   │   ├── Recipes/
│   │   │   ├── Create/
│   │   │   ├── GetById/
│   │   │   ├── GetAll/
│   │   │   ├── GetForUser/
│   │   │   ├── Update/
│   │   │   └── Delete/
│   │   └── Common/
│   │       ├── Recipes/                # RecipeResponse, RecipeErrors
│   │       ├── Users/                  # UserResponse, UserErrors
│   │       ├── Ingredient/             # IngredientDto
│   │       └── Authorization/          # AuthorizationErrors
│   │
│   ├── Infrastructure/                  # External services & database
│   │   ├── Authentication/
│   │   │   ├── PasswordHasher.cs
│   │   │   ├── TokenProvider.cs
│   │   │   ├── UserContext.cs
│   │   │   ├── ClaimsPrincipalExtensions.cs
│   │   │   └── UserContextUnavailableException.cs
│   │   ├── Authorization/
│   │   │   └── AuthorizationService.cs
│   │   ├── Time/
│   │   │   └── DateTimeProvider.cs
│   │   ├── Database/
│   │   │   ├── ApplicationDbContext.cs
│   │   │   ├── Migrations/
│   │   │   └── Factories/
│   │   │       └── ApplicationDbContextFactory.cs
│   │   └── Configurations/
│   │
│   ├── Functions/                       # Azure Functions API
│   │   ├── Endpoints/
│   │   │   ├── Users/
│   │   │   │   ├── Register.cs
│   │   │   │   ├── Login.cs
│   │   │   │   └── GetById.cs
│   │   │   ├── Recipes/
│   │   │   │   ├── Create.cs
│   │   │   │   ├── GetById.cs
│   │   │   │   ├── GetAll.cs
│   │   │   │   ├── GetForUser.cs
│   │   │   │   ├── Update.cs
│   │   │   │   └── Delete.cs
│   │   │   └── OpenApiEndpoints.cs
│   │   ├── Attributes/
│   │   │   └── RequireAuthAttribute.cs
│   │   ├── Extensions/
│   │   │   └── MiddlewareExtensions.cs
│   │   ├── Middleware/
│   │   │   ├── JwtAuthenticationMiddleware.cs
│   │   │   ├── RequestContextLoggingMiddleware.cs
│   │   │   └── ExceptionHandlingMiddleware.cs
│   │   └── Infrastructure/
│   │       ├── CustomResults.cs
│   │       ├── GlobalExceptionHandler.cs
│   │       ├── ProtectedFunctionsScanner.cs
│   │       └── OpenApiConfigurationOptions.cs
│   │
│   └── SharedKernel/
│       ├── Result.cs
│       ├── Error.cs
│       ├── ErrorType.cs
│       ├── ValidationError.cs
│       └── IDateTimeProvider.cs
│
├── tests/
│   ├── Domain.Tests/                    # 8 tests
│   ├── Application.Tests/              # 57 tests
│   ├── Infrastructure.Tests/           # 34 tests
│   └── Functions.Tests/                # 51 tests
│
├── docs/
│   ├── ARCHITECTURE.md                  # This file
│   ├── APPLICATION_LAYER.md             # Business logic details
│   ├── DOMAIN_LAYER.md                  # Entity details
│   ├── INFRASTRUCTURE_LAYER.md          # Database & auth details
│   └── QUICK_START.md                   # Getting started guide
│
└── local.settings.json
```

---

## 🔌 API Endpoints

### Users

| Method | Route | Auth | Description |
|--------|-------|------|-------------|
| POST | `/api/users/register` | ❌ | Register a new user |
| POST | `/api/users/login` | ❌ | Login and get JWT token |
| GET | `/api/users/{id}` | ✅ | Get user by ID |

### Recipes

| Method | Route | Auth | Description |
|--------|-------|------|-------------|
| POST | `/api/recipes` | ✅ | Create a new recipe |
| GET | `/api/recipes` | ✅ | Get all recipes |
| GET | `/api/recipes/{id}` | ✅ | Get recipe by ID (owner only) |
| PATCH | `/api/recipes/{id}` | ✅ | Update recipe (partial, owner only) |
| DELETE | `/api/recipes/{id}` | ✅ | Delete recipe (owner only) |
| GET | `/api/users/{id}/recipes` | ✅ | Get all recipes for a user (owner only) |

### Documentation

| Method | Route | Description |
|--------|-------|-------------|
| GET | `/api/swagger/ui` | Swagger UI |
| GET | `/api/scalar` | Scalar UI (alternative) |

---

## 💻 Technology Stack

### Core Framework
- **.NET 10** - Latest stable framework
- **C# 14** - Latest language features
- **Entity Framework Core 10** - ORM
- **SQL Server** (LocalDB for dev, Azure SQL for prod)

### Authentication & Security
- **JWT (JSON Web Tokens)** - Stateless authentication
- **PBKDF2-SHA512** - Password hashing (500,000 iterations)
- **SymmetricSecurityKey** - Token signing

### Testing
- **xUnit** - Modern test framework
- **Moq** - Mocking library
- **150 Unit Tests** - Full coverage across all layers

### Project Structure
- **Clean Architecture** - Layered separation of concerns
- **Dependency Injection** - Built-in .NET DI container + Scrutor assembly scanning
- **CQRS** - Command/Query separation with custom handler interfaces
- **FluentValidation** - Pipeline validation behaviours
- **Resource Authorization** - Owner-based access control

---

## 🚀 Getting Started

### Prerequisites
- .NET 10 SDK ([Download](https://dotnet.microsoft.com/download))
- SQL Server LocalDB (included with Visual Studio)
- Git
- Visual Studio 2022+ or VS Code

### Clone & Setup

```bash
# Clone repository
git clone https://github.com/raduflorin11/cooking-app-be.git
cd cooking-app-be

# Restore dependencies
dotnet restore

# Build solution
dotnet build

# Run tests (to verify setup)
dotnet test
```

### Create Database

```powershell
# From repository root
./update-database.ps1

# Or manually
dotnet ef database update --project src/Infrastructure --startup-project src/Functions
```

### Verify Setup

```bash
# Build should succeed
dotnet build
# Output: Build succeeded

# Tests should pass
dotnet test tests/Infrastructure.Tests/Infrastructure.Tests.csproj
# Output: Test summary: total: 32, failed: 0, succeeded: 32
```

---

## ⚙️ Configuration

### Local Development (`appsettings.Development.json`)

```json
{
  "ConnectionStrings": {
    "Database": "Server=(localdb)\\mssqllocaldb;Database=CookingAppDb;Trusted_Connection=true;"
  },
  "Jwt": {
    "Secret": "dev-secret-key-this-is-not-secure-only-for-local-development",
    "Issuer": "CookingAppDev",
    "Audience": "CookingAppDevClient",
    "ExpirationInMinutes": 1440
  }
}
```

**Characteristics:**
- ✅ Simple secret (not for production)
- ✅ Long expiration (24 hours) for convenience
- ✅ LocalDB connection string
- ✅ Safe to commit to git

### Local Settings (`src/Functions/local.settings.json`)

```json
{
  "Jwt": {
    "Secret": "super-secret-key-for-local-development-only...",
    "Issuer": "CookingAppDev",
    "Audience": "CookingAppDevClient",
    "ExpirationInMinutes": 1440
  },
  "MockToken": "eyJhbGciOiJIUzI1NiIs..."
}
```

**Usage:**
- Use `MockToken` value for local API testing
- Add to Authorization header: `Bearer <MockToken>`

### Production Configuration

**Never commit production secrets!** Use environment variables:

```bash
# Set in Azure App Service / Container / GitHub Secrets
JWT_SECRET=<cryptographically-strong-secret>
JWT_ISSUER=CookingApp
JWT_AUDIENCE=CookingAppClient
Database__ConnectionString=<production-connection-string>
```

---

## 🔐 Authentication & Security

### Password Hashing

**Algorithm:** PBKDF2-SHA512
**Iterations:** 500,000
**Salt Size:** 16 bytes
**Hash Size:** 32 bytes

```csharp
// Implementation in PasswordHasher.cs
var hash = Rfc2898DeriveBytes.Pbkdf2(
    password, 
    salt, 
    iterations: 500000,              // NIST recommended
    algorithm: HashAlgorithmName.SHA512,
    hashLength: 32
);
```

**Security:**
- ✅ Fixed-time comparison (prevents timing attacks)
- ✅ Random salt per password
- ✅ Industry-standard iterations count
- ✅ Strong cryptographic algorithm

### JWT Token Structure

**Header:**
```json
{
  "alg": "HS256",
  "typ": "JWT"
}
```

**Payload:**
```json
{
  "sub": "user-id-guid",
  "email": "user@example.com",
  "iss": "CookingAppDev",
  "aud": "CookingAppDevClient",
  "exp": 1704070800,
  "iat": 1704067200
}
```

**Claims:**
- `sub` - Subject (User ID)
- `email` - User email
- `iss` - Issuer
- `aud` - Audience
- `exp` - Expiration time
- `iat` - Issued at

---

## 💾 Database Setup

### Entities & Relationships

```
User (1) ──── (Many) Recipe
         ├─ Id (Guid, PK)
         ├─ Username (string, 50 chars, unique)
         ├─ Email (string, 250 chars, unique)
         ├─ PasswordHash (string, 500 chars)
         ├─ CreatedAt (DateTime)
         └─ UpdatedAt (DateTime)

Recipe (1) ──── (Many) Ingredient
       ├─ Id (Guid, PK)
       ├─ Title (string, 200 chars)
       ├─ Description (string, 1000 chars)
       ├─ Instructions (string, max)
       ├─ PreparationTime (TimeSpan)
       ├─ CookingTime (TimeSpan)
       ├─ Servings (int)
       ├─ CreatedByUserId (Guid, FK)
       ├─ CreatedAt (DateTime)
       └─ UpdatedAt (DateTime)

Ingredient
       ├─ Id (Guid, PK)
       ├─ Name (string, 100 chars)
       ├─ Quantity (decimal, precision 10,2)
       ├─ Unit (string, 50 chars)
       └─ RecipeId (Guid, FK)
```

### Database Constraints

**Primary Keys:** All tables use `Guid` primary key
**Foreign Keys:** Cascade delete enabled
**Indexes:** Unique indexes on User.Email, User.Username
**Validation:** MaxLength constraints on all string properties

### EF Core Configurations

Each entity has a dedicated configuration file:
- `UserConfiguration.cs` - User table setup & relationships
- `RecipeConfiguration.cs` - Recipe table setup & relationships
- `IngredientConfiguration.cs` - Ingredient table setup

---

## 🧪 Testing

### Test Coverage

| Project | Tests | Status |
|---------|-------|--------|
| **Infrastructure.Tests** | 32 | ✅ All passing |
| **Domain.Tests** | Pending | ⏳ |
| **Application.Tests** | Pending | ⏳ |

### Infrastructure Tests (32 tests)

**PasswordHasherTests (8 tests)**
- Hash generation with salt
- Password verification
- Case sensitivity
- Various password lengths
- Format validation

**TokenProviderTests (7 tests)**
- Valid JWT generation
- Claims inclusion (sub, email)
- Token issuer/audience
- Expiration time
- Different tokens per user

**UserContextTests (5 tests)**
- User extraction from HTTP context
- Error handling (null context, missing claims)
- Multiple access calls

**ClaimsPrincipalExtensionsTests (6 tests)**
- User ID extraction
- Claim validation
- Error scenarios

**DateTimeProviderTests (4 tests)**
- UTC time accuracy
- Consistency
- DateTime kind validation

### Running Tests

```bash
# Run all infrastructure tests
dotnet test tests/Infrastructure.Tests/Infrastructure.Tests.csproj

# Run specific test class
dotnet test tests/Infrastructure.Tests/Infrastructure.Tests.csproj --filter "PasswordHasherTests"

# Run with verbose output
dotnet test tests/Infrastructure.Tests/Infrastructure.Tests.csproj -v d
```

### Test Philosophy

- **Unit Tests:** Test business logic in isolation with mocked dependencies
- **Arrange-Act-Assert:** Clear test structure
- **Edge Cases:** Test boundary conditions, errors, and null inputs
- **Internal Classes:** Use `InternalsVisibleTo` attribute for testing internal classes

---

## 📝 Development Workflow

### Git Workflow

```bash
# Create feature branch
git checkout -b feature/your-feature-name

# Make changes and commit
git add .
git commit -m "feat: description of changes"

# Push to origin
git push origin feature/your-feature-name

# Create Pull Request on GitHub
```

### Database Migrations

```powershell
# Create new migration
./create-migration.ps1 "AddNewFeature"

# Apply migrations to database
./update-database.ps1

# Or manually:
dotnet ef migrations add AddNewFeature --project src/Infrastructure --startup-project src/Functions
dotnet ef database update --project src/Infrastructure --startup-project src/Functions
```

**Migration files location:** `src/Infrastructure/Database/Migrations/`

### Code Quality

**Build & Test Before Commit:**
```bash
# Build entire solution
dotnet build

# Run all tests
dotnet test

# Only commit if both succeed
git add .
git commit -m "..."
```

**Architecture Rules:**
- Domain layer: No external dependencies
- Infrastructure: Implements Domain abstractions
- Application: Uses Domain & Infrastructure
- Tests: Can depend on all layers

### Local Development Tips

**1. Use Mock Token for Testing**
```bash
# Copy MockToken from local.settings.json
# Use in API requests
Authorization: Bearer eyJhbGciOiJIUzI1NiIs...
```

**2. Database Troubleshooting**
```powershell
# If database issues, reset it:
Remove-Item "C:\Users\<username>\AppData\Local\Microsoft\Microsoft SQL Server Local DB\Instances\mssqllocaldb\CookingAppDb.mdf" -Force
./update-database.ps1
```

**3. Dependency Injection**
- Services registered in `DependencyInjection.cs`
- Use constructor injection in classes
- Never use `new` for infrastructure services

---

## 📚 Additional Resources

### Clean Architecture
- [Clean Code by Robert C. Martin](https://www.amazon.com/Clean-Code-Handbook-Software-Craftsmanship/dp/0132350882)
- [Microsoft Clean Architecture Guide](https://docs.microsoft.com/en-us/dotnet/architecture/clean-code/)

### Entity Framework Core
- [EF Core Documentation](https://docs.microsoft.com/en-us/ef/core/)
- [Configuration Best Practices](https://docs.microsoft.com/en-us/ef/core/modeling/relationships)

### JWT & Security
- [JWT.io](https://jwt.io) - JWT explanation & debugging
- [OWASP Authentication Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Authentication_Cheat_Sheet.html)

### .NET 10
- [.NET 10 Documentation](https://learn.microsoft.com/en-us/dotnet/core/whats-new/dotnet-10)
- [C# 14 Features](https://learn.microsoft.com/en-us/dotnet/csharp/whats-new/csharp-14)

---

## 🔄 Next Steps

1. **Application Layer** - Implement use cases/commands
2. **Domain Events** - Add event publishing for complex operations
3. **Repository Pattern** - Add generic repository for data access
4. **API Functions** - Implement Azure Functions endpoints
5. **Integration Tests** - Test database operations
6. **E2E Tests** - Test complete workflows
7. **Docker** - Containerize application
8. **CI/CD** - GitHub Actions pipeline

---

## 📞 Support

For questions or issues:
1. Check existing documentation
2. Review test files for usage examples
3. Consult SOLID principles & Clean Architecture resources
4. Create GitHub issue with detailed information

---

**Last Updated:** January 2025
**Status:** Infrastructure Complete ✅
**Test Coverage:** 32/32 tests passing ✅
