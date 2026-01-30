# 🍳 Cooking App Backend

A clean architecture-based .NET 10 Azure Functions API for managing recipes, ingredients, and user authentication.

[![Build Status](https://img.shields.io/badge/build-passing-brightgreen)]()
[![Tests](https://img.shields.io/badge/tests-101%20passing-brightgreen)]()
[![.NET Version](https://img.shields.io/badge/.NET-10-blue)]()
[![Azure Functions](https://img.shields.io/badge/Azure%20Functions-Isolated%20Worker-blue)]()
[![License](https://img.shields.io/badge/license-MIT-green)]()

---

## ✨ Features

- ✅ **Azure Functions Isolated Worker** - Serverless HTTP API
- ✅ **JWT Authentication** - Secure token-based auth with custom middleware
- ✅ **User Management** - Register, login, and profile retrieval
- ✅ **Recipe Management** - Create recipes with ingredients
- ✅ **Clean Architecture** - Domain, Application, Infrastructure, Functions layers
- ✅ **CQRS Pattern** - Commands and Queries with handlers
- ✅ **Validation** - FluentValidation with behaviour pipeline
- ✅ **OpenAPI/Swagger** - Auto-generated API documentation
- ✅ **101 Unit Tests** - Comprehensive test coverage

---

## 🚀 Quick Start

### Prerequisites

- .NET 10 SDK
- SQL Server LocalDB
- Azure Functions Core Tools (optional, for CLI)

### Setup

```bash
# Clone and restore
git clone https://github.com/raduflorin11/cooking-app-be.git
cd cooking-app-be
dotnet restore

# Build and test
dotnet build
dotnet test

# Create database
./update-database.ps1

# Run the API
cd src/Functions
func start
# Or press F5 in Visual Studio
```

### Access the API

- **Swagger UI:** http://localhost:7071/api/swagger/ui
- **Scalar UI:** http://localhost:7071/api/scalar

---

## 🔌 API Endpoints

### Users

| Method | Route | Auth | Description |
|--------|-------|:----:|-------------|
| POST | `/api/users/register` | ❌ | Register a new user |
| POST | `/api/users/login` | ❌ | Login and get JWT token |
| GET | `/api/users/{id}` | 🔒 | Get user by ID |

### Recipes

| Method | Route | Auth | Description |
|--------|-------|:----:|-------------|
| POST | `/api/recipes` | 🔒 | Create a new recipe |

### Documentation

| Method | Route | Description |
|--------|-------|-------------|
| GET | `/api/swagger/ui` | Swagger UI |
| GET | `/api/scalar` | Scalar UI (alternative) |
| GET | `/api/openapi/v3.json` | OpenAPI specification |

---

## 📖 Example Usage

### 1. Register a User

```bash
curl -X POST http://localhost:7071/api/users/register \
  -H "Content-Type: application/json" \
  -d '{
    "email": "chef@example.com",
    "username": "masterchef",
    "password": "SecurePass123!"
  }'
```

**Response:** `"f80eccbb-44fb-4fa5-b934-ae948a843480"` (User ID)

### 2. Login

```bash
curl -X POST http://localhost:7071/api/users/login \
  -H "Content-Type: application/json" \
  -d '{
    "email": "chef@example.com",
    "password": "SecurePass123!"
  }'
```

**Response:** `"eyJhbGciOiJIUzI1NiIs..."` (JWT Token)

### 3. Create a Recipe (Authenticated)

```bash
curl -X POST http://localhost:7071/api/recipes \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer eyJhbGciOiJIUzI1NiIs..." \
  -d '{
    "title": "Chocolate Cake",
    "description": "Delicious homemade chocolate cake",
    "instructions": [
      "Preheat oven to 350°F",
      "Mix dry ingredients",
      "Add wet ingredients",
      "Bake for 30 minutes"
    ],
    "preparationTime": "00:20:00",
    "cookingTime": "00:30:00",
    "servings": 8,
    "ingredients": [
      {"name": "Flour", "quantity": 200, "unit": "grams"},
      {"name": "Sugar", "quantity": 150, "unit": "grams"},
      {"name": "Cocoa Powder", "quantity": 50, "unit": "grams"},
      {"name": "Eggs", "quantity": 3, "unit": "pieces"}
    ]
  }'
```

**Response:** `"a1b2c3d4-e5f6-7890-abcd-ef1234567890"` (Recipe ID)

---

## 🏗️ Architecture

### Layered Clean Architecture

```
┌─────────────────────────────────────────────────────────────┐
│                    Functions Layer                          │
│        (Azure Functions, Middleware, OpenAPI)               │
├─────────────────────────────────────────────────────────────┤
│                  Application Layer                          │
│     (Commands, Queries, Handlers, Validators)               │
├─────────────────────────────────────────────────────────────┤
│                  Domain Layer                               │
│              (Entities, Business Logic)                     │
├─────────────────────────────────────────────────────────────┤
│               Infrastructure Layer                          │
│        (Database, Authentication, EF Core)                  │
├─────────────────────────────────────────────────────────────┤
│                  SharedKernel                               │
│          (Result Pattern, Error Types)                      │
└─────────────────────────────────────────────────────────────┘
```

### Middleware Pipeline

```
HTTP Request
     │
     ▼
┌─────────────────────────────┐
│  JwtAuthenticationMiddleware │ ─── Validates JWT, sets HttpContext.User
└─────────────────────────────┘
     │
     ▼
┌─────────────────────────────┐
│ RequestContextLoggingMiddleware │ ─── Adds Correlation-Id to logs
└─────────────────────────────┘
     │
     ▼
┌─────────────────────────────┐
│  ExceptionHandlingMiddleware │ ─── Returns ProblemDetails on errors
└─────────────────────────────┘
     │
     ▼
┌─────────────────────────────┐
│      Azure Function         │ ─── Your endpoint logic
└─────────────────────────────┘
```

---

## 📁 Project Structure

```
cooking-app-be/
├── src/
│   ├── Domain/                  # Entities (User, Recipe, Ingredient)
│   ├── Application/             # CQRS handlers, validators, behaviours
│   │   ├── Users/
│   │   │   ├── Register/
│   │   │   ├── Login/
│   │   │   └── GetById/
│   │   ├── Recipes/
│   │   │   └── Create/
│   │   └── Abstractions/
│   │       ├── Messaging/       # ICommand, IQuery interfaces
│   │       └── Behaviours/      # Validation, Logging decorators
│   ├── Infrastructure/          # EF Core, Authentication
│   │   ├── Authentication/
│   │   ├── Database/
│   │   └── Configurations/
│   ├── SharedKernel/            # Result pattern, Error types
│   └── Functions/               # Azure Functions API
│       ├── Endpoints/
│       │   ├── Users/
│       │   └── Recipes/
│       ├── Middleware/
│       └── Infrastructure/
├── tests/
│   ├── Domain.Tests/
│   ├── Application.Tests/
│   ├── Infrastructure.Tests/
│   └── Functions.Tests/
└── docs/
    ├── ARCHITECTURE.md
    ├── FUNCTIONS_LAYER.md
    ├── APPLICATION_LAYER.md
    ├── DOMAIN_LAYER.md
    ├── INFRASTRUCTURE_LAYER.md
    └── QUICK_START.md
```

---

## 🔐 Security

### Password Requirements

- Minimum 6 characters
- At least one uppercase letter (A-Z)
- At least one lowercase letter (a-z)
- At least one digit (0-9)
- At least one special character (!@#$%^&*)

### JWT Authentication

| Property | Value |
|----------|-------|
| Algorithm | HS256 (HMAC-SHA256) |
| Expiration | 24 hours (configurable) |
| Claims | sub, email, iss, aud, exp, iat |

### Password Hashing

| Property | Value |
|----------|-------|
| Algorithm | PBKDF2-SHA512 |
| Iterations | 500,000 (NIST recommended) |
| Salt Size | 16 bytes (random per password) |
| Hash Size | 32 bytes |

---

## 🧪 Testing

```bash
# Run all tests
dotnet test

# Run with verbosity
dotnet test --verbosity normal

# Run specific project
dotnet test tests/Functions.Tests

# Run with coverage
dotnet test --collect:"XPlat Code Coverage"
```

### Test Summary

| Project | Tests | Coverage |
|---------|:-----:|:--------:|
| Application.Tests | ~40 | Handlers, Validators |
| Infrastructure.Tests | ~30 | Auth, Database |
| Functions.Tests | 31 | Endpoints, Middleware |
| **Total** | **101** | ✅ All Passing |

---

## ⚙️ Configuration

### local.settings.json

```json
{
  "IsEncrypted": false,
  "Values": {
    "AzureWebJobsStorage": "UseDevelopmentStorage=true",
    "FUNCTIONS_WORKER_RUNTIME": "dotnet-isolated",
    "Jwt:Secret": "your-secret-key-at-least-32-characters-long",
    "Jwt:Issuer": "CookingAppDev",
    "Jwt:Audience": "CookingAppDevClient",
    "Jwt:ExpirationInMinutes": 1440
  },
  "ConnectionStrings": {
    "Database": "Server=(localdb)\\mssqllocaldb;Database=CookingApp;Trusted_Connection=true;"
  }
}
```

---

## 📚 Documentation

| Document | Description |
|----------|-------------|
| [QUICK_START.md](docs/QUICK_START.md) | 5-minute setup guide |
| [ARCHITECTURE.md](docs/ARCHITECTURE.md) | Complete architecture overview |
| [FUNCTIONS_LAYER.md](docs/FUNCTIONS_LAYER.md) | API layer and middleware details |
| [APPLICATION_LAYER.md](docs/APPLICATION_LAYER.md) | CQRS and business logic |
| [DOMAIN_LAYER.md](docs/DOMAIN_LAYER.md) | Entity documentation |
| [INFRASTRUCTURE_LAYER.md](docs/INFRASTRUCTURE_LAYER.md) | Database and auth implementation |

---

## 🛣️ Roadmap

### ✅ Phase 1 - Foundation (Complete)

- [x] User registration with validation
- [x] User login with JWT token generation
- [x] Get user profile (authenticated)
- [x] Create recipe with ingredients (authenticated)
- [x] JWT authentication middleware
- [x] Exception handling middleware
- [x] Request logging with correlation IDs
- [x] OpenAPI/Swagger documentation
- [x] 101 unit tests

### 📋 Phase 2 - Recipe Features (Planned)

- [ ] Get recipe by ID
- [ ] List all recipes with pagination
- [ ] Update recipe (owner only)
- [ ] Delete recipe (owner only)
- [ ] Search recipes by title/ingredient
- [ ] Recipe categories and tags
- [ ] Get user's recipes

### 📋 Phase 3 - Advanced Features (Planned)

- [ ] Recipe images (Azure Blob Storage)
- [ ] User favorites/bookmarks
- [ ] Recipe ratings and reviews
- [ ] Social features (follow users)
- [ ] Meal planning
- [ ] Shopping list generation
- [ ] CI/CD pipeline (GitHub Actions)
- [ ] Docker containerization
- [ ] Azure deployment

---

## 🛠️ Development

### Common Commands

```bash
# Build
dotnet build

# Test
dotnet test

# Run locally
cd src/Functions && func start

# Create migration
dotnet ef migrations add MigrationName --project src/Infrastructure --startup-project src/Functions

# Update database
dotnet ef database update --project src/Infrastructure --startup-project src/Functions

# Clean and rebuild
dotnet clean && dotnet build
```

### Using Swagger UI

1. Start the application
2. Navigate to http://localhost:7071/api/swagger/ui
3. Call `POST /api/users/login` with credentials
4. Copy the JWT token from response
5. Click **Authorize** button
6. Enter the token (without quotes)
7. Call authenticated endpoints

---

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/amazing-feature`)
3. Commit your changes (`git commit -m 'Add amazing feature'`)
4. Push to the branch (`git push origin feature/amazing-feature`)
5. Open a Pull Request

---

## 📄 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

---

## 👨‍💻 Author

**Radu Florin** - [GitHub](https://github.com/raduflorin11)

---

<p align="center">
  Made with ❤️ using .NET 10 and Azure Functions
</p>
