# Quick Start Guide

## ⚡ 5-Minute Setup

### 1. Clone & Restore
```bash
git clone https://github.com/raduflorin11/cooking-app-be.git
cd cooking-app-be
dotnet restore
```

### 2. Build & Test
```bash
dotnet build
dotnet test
```

### 3. Setup Database
```powershell
./update-database.ps1
```

### 4. Run the Application
```bash
cd src/Functions
func start
```

Or press **F5** in Visual Studio with Functions project as startup.

### 5. Access the API
- **Swagger UI:** http://localhost:7071/api/swagger/ui
- **Scalar UI:** http://localhost:7071/api/scalar

✅ **Done!** Your environment is ready.

---

## 📂 Key Files to Know

| File | Purpose |
|------|---------|
| `src/Functions/Program.cs` | Host & middleware configuration |
| `src/Functions/local.settings.json` | JWT config & connection strings |
| `src/Infrastructure/DependencyInjection.cs` | Service registration |
| `src/Application/DependencyInjection.cs` | CQRS handler registration |
| `docs/FUNCTIONS_LAYER.md` | API layer documentation |

---

## 🔑 Testing the API

### 1. Register a User
```bash
curl -X POST http://localhost:7071/api/users/register \
  -H "Content-Type: application/json" \
  -d '{"email":"test@test.com","username":"testuser","password":"Test123!"}'
```

### 2. Login to Get Token
```bash
curl -X POST http://localhost:7071/api/users/login \
  -H "Content-Type: application/json" \
  -d '{"email":"test@test.com","password":"Test123!"}'
```

### 3. Use Token for Protected Endpoints
```bash
curl -X GET http://localhost:7071/api/users/{userId} \
  -H "Authorization: Bearer eyJhbGciOiJIUzI1NiIs..."
```

---

## 🧪 Using Swagger UI

1. Navigate to `http://localhost:7071/api/swagger/ui`
2. Call **POST /api/users/login** with credentials
3. Copy the JWT token from response (without quotes)
4. Click **Authorize** button (🔒)
5. Paste the token and click **Authorize**
6. Call protected endpoints (GetById, CreateRecipe)

---

## 📝 Common Commands

```bash
# Build
dotnet build

# Run tests
dotnet test

# Run Functions locally
cd src/Functions && func start

# Create migration
./create-migration.ps1 "MigrationName"

# Update database
./update-database.ps1

# Clean build
dotnet clean && dotnet build
```

---

## 🗂️ Project Structure (Quick View)

```
src/
├── Domain/          # Entities (User, Recipe, Ingredient)
├── Application/     # CQRS handlers, validators, behaviours
├── Infrastructure/  # Database, Auth, Authorization, EF Core
├── SharedKernel/    # Result pattern, Error types
└── Functions/       # Azure Functions API ✅

tests/
├── Domain.Tests/          # 8 tests
├── Application.Tests/     # 57 tests
├── Infrastructure.Tests/  # 34 tests
└── Functions.Tests/       # 51 tests
```

---

## 🔒 Password Requirements

- Minimum 6 characters
- At least one uppercase letter
- At least one lowercase letter
- At least one digit
- At least one special character

**Example:** `SecurePassword123!`
└── Infrastructure.Tests/  # 32 unit tests (✅ PASSING)
```

---

## 🚨 Troubleshooting

**Build fails?**
```bash
dotnet clean
dotnet restore
dotnet build
```

**Tests fail?**
- Check `local.settings.json` exists
- Verify JWT config is present
- Run: `dotnet test --verbosity normal`

**Database issues?**
```powershell
# Reset database (deletes all data)
./update-database.ps1 --reset
```

**Can't find MockToken?**
- Open `src/Functions/local.settings.json`
- Look for `"MockToken"` key under root level

---

## ✅ Infrastructure Layer Status

| Component | Status |
|-----------|--------|
| Password Hashing | ✅ Complete (PBKDF2-SHA512) |
| JWT Tokens | ✅ Complete |
| User Context | ✅ Complete |
| Authorization | ✅ Complete (owner-based) |
| Database | ✅ Complete (LocalDB) |
| EF Core Config | ✅ Complete |
| Unit Tests | ✅ 34/34 Passing |
| Dependency Injection | ✅ Complete |

---

## 📖 Documentation Files

- **ARCHITECTURE.md** - Complete architecture & design
- **QUICK_START.md** - This file (5-minute setup)
- **Domain Model** - See `src/Domain/Entities/` folder
- **Tests** - See `tests/Infrastructure.Tests/` folder

---

## 🎯 Current Status: Phase Two Complete

All CRUD endpoints for Users and Recipes are implemented with:
1. CQRS pattern (commands + queries)
2. FluentValidation pipeline
3. Logging pipeline behaviour
4. Resource-based authorization (owner checks)
5. 150 total tests across all layers

---

**Status:** Ready to develop! 🚀
