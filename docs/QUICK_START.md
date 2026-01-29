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

### 4. Verify Everything Works
```bash
# Should show: Build succeeded
dotnet build

# Should show: Test summary: total: 32, failed: 0, succeeded: 32
dotnet test tests/Infrastructure.Tests/Infrastructure.Tests.csproj
```

✅ **Done!** Your environment is ready.

---

## 📂 Key Files to Know

| File | Purpose |
|------|---------|
| `src/Infrastructure/DependencyInjection.cs` | Service registration |
| `src/Infrastructure/Database/ApplicationDbContext.cs` | Database context |
| `src/Functions/local.settings.json` | Local JWT config & mock token |
| `appsettings.Development.json` | Dev environment settings |
| `.gitignore` | Git ignore rules |

---

## 🔑 Local Testing

### Use Mock Token
```
From local.settings.json, copy the "MockToken" value

Add to API requests:
Authorization: Bearer <MockToken>
```

### Add to Postman
1. Open Postman
2. Create request
3. Go to "Authorization" tab
4. Select "Bearer Token"
5. Paste MockToken value
6. Send request

---

## 📝 Common Commands

```bash
# Build
dotnet build

# Run tests
dotnet test

# Create migration
./create-migration.ps1 "MigrationName"

# Update database
./update-database.ps1

# Clean build
dotnet clean
dotnet build
```

---

## 🗂️ Project Structure (Quick View)

```
src/
├── Domain/          # Entities (User, Recipe, Ingredient)
├── Application/     # Use cases & abstractions
├── Infrastructure/  # Database, Auth, EF Core (✅ COMPLETE)
├── SharedKernel/    # Shared interfaces
└── Functions/       # API endpoints (future)

tests/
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
| Database | ✅ Complete (LocalDB) |
| EF Core Config | ✅ Complete |
| Unit Tests | ✅ 32/32 Passing |
| Dependency Injection | ✅ Complete |

---

## 📖 Documentation Files

- **ARCHITECTURE.md** - Complete architecture & design
- **QUICK_START.md** - This file (5-minute setup)
- **Domain Model** - See `src/Domain/Entities/` folder
- **Tests** - See `tests/Infrastructure.Tests/` folder

---

## 🎯 Next Phase: Application Layer

Once comfortable with this setup:
1. Review `Application/Abstractions/` interfaces
2. Create application services/commands
3. Add Application.Tests
4. Implement business logic

---

**Status:** Ready to develop! 🚀
