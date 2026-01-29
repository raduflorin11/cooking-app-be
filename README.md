# 🍳 Cooking App Backend

A clean architecture-based .NET 10 application for managing recipes, ingredients, and user authentication.

[![Build Status](https://img.shields.io/badge/build-passing-brightgreen)]()
[![Tests](https://img.shields.io/badge/tests-32%2F32%20passing-brightgreen)]()
[![Code Coverage](https://img.shields.io/badge/coverage-infrastructure%20100%25-brightgreen)]()
[![.NET Version](https://img.shields.io/badge/.NET-10-blue)]()
[![License](https://img.shields.io/badge/license-MIT-green)]()

---

## 📚 Documentation

Start here based on your needs:

| Document | Purpose |
|----------|---------|
| **[QUICK_START.md](QUICK_START.md)** | ⚡ 5-minute setup guide |
| **[ARCHITECTURE.md](ARCHITECTURE.md)** | 🏗️ Complete architecture overview |
| **[INFRASTRUCTURE_LAYER.md](INFRASTRUCTURE_LAYER.md)** | 🔐 Infrastructure layer deep dive |

---

## ✨ Features

### ✅ Complete
- **Infrastructure Layer** - Database, authentication, DI
  - ✅ Password hashing (PBKDF2-SHA512)
  - ✅ JWT token generation
  - ✅ User context extraction
  - ✅ Entity Framework Core with migrations
  - ✅ 32 unit tests (all passing)

### 📋 Planned
- **Application Layer** - Use cases, commands, queries
- **API Endpoints** - Azure Functions REST API
- **Integration Tests** - End-to-end testing
- **Docker** - Container support
- **CI/CD** - GitHub Actions pipeline

---

## 🚀 Quick Start

### Prerequisites
- .NET 10 SDK
- SQL Server LocalDB
- Git

### Setup (5 minutes)

```bash
# 1. Clone & restore
git clone https://github.com/raduflorin11/cooking-app-be.git
cd cooking-app-be
dotnet restore

# 2. Build & test
dotnet build
dotnet test

# 3. Create database
./update-database.ps1

# ✅ Done! Everything is ready
```

See [QUICK_START.md](QUICK_START.md) for detailed setup instructions.

---

## 🏗️ Architecture

### Layered Clean Architecture

```
┌─────────────────────────────────────────┐
│          API Layer (Azure Functions)    │
├─────────────────────────────────────────┤
│         Application Layer (CQRS)        │
├─────────────────────────────────────────┤
│    Domain Layer (Business Logic)        │
├─────────────────────────────────────────┤
│   Infrastructure Layer (Database, Auth) │
└─────────────────────────────────────────┘
```

### Key Technologies

| Layer | Technology |
|-------|-----------|
| **API** | Azure Functions (.NET Worker) |
| **Application** | CQRS pattern (planned) |
| **Domain** | C# 14 entities |
| **Infrastructure** | EF Core 10, SQL Server, JWT |
| **Testing** | xUnit, Moq |

See [ARCHITECTURE.md](ARCHITECTURE.md) for complete architecture details.

---

## 📁 Project Structure

```
cooking-app-be/
├── src/
│   ├── Domain/              # Business entities
│   ├── Application/         # Use cases & abstractions
│   ├── Infrastructure/      # ✅ COMPLETE
│   ├── SharedKernel/        # Shared interfaces
│   └── Functions/           # API endpoints (future)
├── tests/
│   ├── Domain.Tests/
│   ├── Application.Tests/
│   └── Infrastructure.Tests/    # ✅ 32/32 passing
├── docs/
│   ├── ARCHITECTURE.md
│   ├── QUICK_START.md
│   └── INFRASTRUCTURE_LAYER.md
└── README.md
```

---

## 🔐 Authentication & Security

### Password Hashing
- **Algorithm:** PBKDF2-SHA512
- **Iterations:** 500,000 (NIST standard)
- **Salt:** 16 bytes (random per password)
- **Protection:** Fixed-time comparison

### JWT Tokens
- **Algorithm:** HS256 (HMAC-SHA256)
- **Claims:** sub, email, iss, aud, exp, iat
- **Expiration:** Configurable (24h dev, 60m prod)
- **Storage:** Secure httpOnly cookies (recommended)

---

## 💾 Database

### Entities
- **User** - Account information (email, username, password hash)
- **Recipe** - Recipe details (title, description, times, servings)
- **Ingredient** - Recipe ingredients (name, quantity, unit)

### Relationships
```
User (1) --→ (Many) Recipe --→ (Many) Ingredient
```

### Constraints
- Unique indexes: Email, Username
- Foreign keys: Cascade delete
- Validation: MaxLength on all strings
- Data types: Guid PKs, datetime timestamps

See [ARCHITECTURE.md](ARCHITECTURE.md#-database-setup) for full schema.

---

## 🧪 Testing

### Test Results
```
Infrastructure Tests: 32 passed, 0 failed ✅
Domain Tests: Pending
Application Tests: Pending
```

### Test Coverage
| Module | Tests | Status |
|--------|-------|--------|
| PasswordHasher | 8 | ✅ All passing |
| TokenProvider | 7 | ✅ All passing |
| UserContext | 5 | ✅ All passing |
| ClaimsPrincipalExtensions | 6 | ✅ All passing |
| DateTimeProvider | 4 | ✅ All passing |

### Run Tests
```bash
# All tests
dotnet test

# Infrastructure only
dotnet test tests/Infrastructure.Tests/Infrastructure.Tests.csproj

# Specific test class
dotnet test --filter "PasswordHasherTests"
```

---

## 🛠️ Development

### Build
```bash
dotnet build
```

### Database Migrations
```powershell
# Create migration
./create-migration.ps1 "FeatureName"

# Apply migrations
./update-database.ps1
```

### Code Style
- C# 14 features
- SOLID principles
- Clean architecture patterns
- Async/await for I/O

---

## 📝 Configuration

### Local Development
```json
{
  "Jwt": {
    "Secret": "dev-secret-key-...",
    "Issuer": "CookingAppDev",
    "Audience": "CookingAppDevClient",
    "ExpirationInMinutes": 1440
  },
  "MockToken": "eyJhbGciOiJIUzI1NiIs..."
}
```

### Production
Use **environment variables only**:
```bash
JWT_SECRET=<cryptographically-strong-secret>
JWT_ISSUER=CookingApp
JWT_AUDIENCE=CookingAppClient
Database__ConnectionString=<production-connection>
```

---

## 🚀 Deployment

### Azure App Service
```bash
# Set secrets
az functionapp config appsettings set \
  --name <app-name> \
  --resource-group <group> \
  --settings JWT_SECRET=... JWT_ISSUER=...

# Deploy
func azure functionapp publish <app-name>
```

### Docker
```bash
docker build -t cooking-app-backend .
docker run -e JWT_SECRET=... cooking-app-backend
```

---

## 📚 Learning Resources

### Architecture
- [Clean Architecture by Robert C. Martin](https://www.amazon.com/Clean-Code-Handbook-Software-Craftsmanship/dp/0132350882)
- [Microsoft Clean Architecture Guide](https://docs.microsoft.com/en-us/dotnet/architecture/clean-code/)

### Security
- [OWASP Authentication Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Authentication_Cheat_Sheet.html)
- [JWT.io](https://jwt.io)

### .NET & EF Core
- [.NET 10 Documentation](https://learn.microsoft.com/en-us/dotnet/)
- [EF Core Best Practices](https://docs.microsoft.com/en-us/ef/core/)

---

## 🔄 Development Workflow

```bash
# 1. Create feature branch
git checkout -b feature/my-feature

# 2. Make changes
# ... edit files ...

# 3. Test locally
dotnet build
dotnet test

# 4. Commit & push
git add .
git commit -m "feat: description"
git push origin feature/my-feature

# 5. Create Pull Request on GitHub
```

---

## 📞 Support

1. Check [ARCHITECTURE.md](ARCHITECTURE.md)
2. Review test files for examples
3. See [INFRASTRUCTURE_LAYER.md](INFRASTRUCTURE_LAYER.md) for details
4. Create GitHub issue with details

---

## 📋 Checklist for New Developers

- [ ] Clone repository
- [ ] Run `dotnet restore`
- [ ] Run `dotnet build` (should pass)
- [ ] Run `dotnet test` (32/32 should pass)
- [ ] Run `./update-database.ps1` (database created)
- [ ] Review [ARCHITECTURE.md](ARCHITECTURE.md)
- [ ] Review [INFRASTRUCTURE_LAYER.md](INFRASTRUCTURE_LAYER.md)
- [ ] Explore test files in `tests/` folder
- [ ] Ready to contribute! ✅

---

## 📊 Project Status

| Component | Status | Notes |
|-----------|--------|-------|
| **Domain Layer** | ✅ Complete | User, Recipe, Ingredient entities |
| **Infrastructure Layer** | ✅ Complete | Auth, DB, DI - 32/32 tests passing |
| **Application Layer** | ⏳ Pending | Ready to implement use cases |
| **API Functions** | ⏳ Pending | Azure Functions endpoints |
| **CI/CD** | ⏳ Pending | GitHub Actions pipeline |
| **Docker** | ⏳ Pending | Container support |

---

## 📄 License

MIT License - Feel free to use this as a template for your projects.

---

## 🎯 Next Steps

1. **Set up locally** - Follow [QUICK_START.md](QUICK_START.md)
2. **Learn architecture** - Read [ARCHITECTURE.md](ARCHITECTURE.md)
3. **Understand infrastructure** - Study [INFRASTRUCTURE_LAYER.md](INFRASTRUCTURE_LAYER.md)
4. **Review tests** - Look at `tests/Infrastructure.Tests/`
5. **Start building** - Implement Application layer features

---

**Last Updated:** January 2025  
**Maintained By:** [Your Name]  
**Repository:** [GitHub Link](https://github.com/raduflorin11/cooking-app-be)

