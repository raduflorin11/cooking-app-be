# Functions Layer Documentation

## 📋 Overview

The Functions layer is the **API entry point** for the Cooking App. It's implemented as an **Azure Functions Isolated Worker** project using .NET 10.

This layer handles:
- 🌐 HTTP endpoints (Azure Functions with HTTP triggers)
- 🔐 JWT authentication middleware
- 📝 Request/response mapping
- 🔄 OpenAPI/Swagger documentation
- ⚠️ Global exception handling
- 📊 Request logging with correlation IDs

---

## 🏗️ Architecture

```
┌─────────────────────────────────────────────────────────────┐
│                    Incoming HTTP Request                     │
└─────────────────────────────────────────────────────────────┘
                              │
                              ▼
┌─────────────────────────────────────────────────────────────┐
│  1. JwtAuthenticationMiddleware                             │
│     • Validates JWT from Authorization header               │
│     • Populates HttpContext.User with claims                │
│     • Syncs IHttpContextAccessor                            │
└─────────────────────────────────────────────────────────────┘
                              │
                              ▼
┌─────────────────────────────────────────────────────────────┐
│  2. RequestContextLoggingMiddleware                         │
│     • Extracts Correlation-Id header                        │
│     • Pushes to Serilog LogContext                          │
└─────────────────────────────────────────────────────────────┘
                              │
                              ▼
┌─────────────────────────────────────────────────────────────┐
│  3. ExceptionHandlingMiddleware                             │
│     • Catches unhandled exceptions                          │
│     • Returns ProblemDetails response                       │
└─────────────────────────────────────────────────────────────┘
                              │
                              ▼
┌─────────────────────────────────────────────────────────────┐
│  4. Azure Function Endpoint                                  │
│     • Register, Login, GetById, CreateRecipe                │
└─────────────────────────────────────────────────────────────┘
```

---

## 📁 Project Structure

```
src/Functions/
├── Endpoints/
│   ├── Users/
│   │   ├── Register.cs          # POST /api/users/register
│   │   ├── Login.cs             # POST /api/users/login
│   │   └── GetById.cs           # GET /api/users/{id} 🔒
│   ├── Recipes/
│   │   └── CreateRecipe.cs      # POST /api/recipes 🔒
│   └── OpenApiEndpoints.cs      # GET /api/scalar
│
├── Middleware/
│   ├── JwtAuthenticationMiddleware.cs
│   ├── RequestContextLoggingMiddleware.cs
│   └── ExceptionHandlingMiddleware.cs
│
├── Extensions/
│   └── MiddlewareExtensions.cs
│
├── Infrastructure/
│   ├── CustomResults.cs         # ProblemDetails helper
│   ├── GlobalExceptionHandler.cs
│   └── OpenApiConfigurationOptions.cs
│
├── Program.cs                   # Host configuration
├── DependencyInjection.cs       # Service registration
├── local.settings.json          # Local configuration
└── Functions.csproj
```

🔒 = Requires JWT authentication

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

### Documentation

| Method | Route | Description |
|--------|-------|-------------|
| GET | `/api/swagger/ui` | Swagger UI |
| GET | `/api/scalar` | Scalar UI (alternative) |
| GET | `/api/openapi/v3.json` | OpenAPI specification |

---

## 🔐 Authentication

### JWT Configuration

Configure in `local.settings.json`:

```json
{
  "Values": {
    "Jwt:Secret": "your-secret-key-at-least-32-characters",
    "Jwt:Issuer": "CookingAppDev",
    "Jwt:Audience": "CookingAppDevClient",
    "Jwt:ExpirationInMinutes": 1440
  }
}
```

### Authentication Flow

1. **Register** → `POST /api/users/register`
   ```json
   {
     "email": "user@example.com",
     "username": "username",
     "password": "SecurePassword123!"
   }
   ```

2. **Login** → `POST /api/users/login`
   ```json
   {
     "email": "user@example.com",
     "password": "SecurePassword123!"
   }
   ```
   Returns: `"eyJhbGciOiJIUzI1NiIs..."`

3. **Use Token** → Add header to protected endpoints:
   ```
   Authorization: Bearer eyJhbGciOiJIUzI1NiIs...
   ```

### Using Swagger UI

1. Navigate to `http://localhost:7071/api/swagger/ui`
2. Call **Login** endpoint
3. Copy the JWT token (without quotes)
4. Click **Authorize** button (🔒)
5. Enter: `eyJhbGciOiJIUzI1...` (just the token)
6. Call protected endpoints

---

## 🔧 Middleware

### JwtAuthenticationMiddleware

**Purpose:** Validates JWT tokens and populates `HttpContext.User`

**Key Features:**
- Extracts token from `Authorization: Bearer <token>` header
- Validates signature, issuer, audience, and expiration
- Removes surrounding quotes (common copy-paste issue)
- Syncs `IHttpContextAccessor` for downstream services

```csharp
// Registered in Program.cs
worker.UseJwtAuthentication();
```

### RequestContextLoggingMiddleware

**Purpose:** Adds correlation IDs to all logs for request tracing

**Key Features:**
- Extracts `Correlation-Id` header if present
- Falls back to `FunctionContext.InvocationId`
- Pushes to Serilog `LogContext`

### ExceptionHandlingMiddleware

**Purpose:** Global exception handler returning ProblemDetails

**Key Features:**
- Catches all unhandled exceptions
- Returns RFC 7807 ProblemDetails response
- Logs exception details

---

## 📝 Creating New Endpoints

### Template for Authenticated Endpoint

```csharp
using Application.Abstractions.Messaging;
using Functions.Infrastructure;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.WebJobs.Extensions.OpenApi.Core.Attributes;
using Microsoft.Azure.WebJobs.Extensions.OpenApi.Core.Enums;
using Microsoft.OpenApi.Models;
using SharedKernel;
using System.Net;

public sealed class MyEndpoint(ICommandHandler<MyCommand, MyResponse> handler)
{
    public sealed record Request(/* properties */);

    [Function(nameof(MyEndpoint))]
    [OpenApiOperation(operationId: "MyOperation", tags: ["MyTag"])]
    [OpenApiSecurity("bearer_auth", SecuritySchemeType.Http, 
        Scheme = OpenApiSecuritySchemeType.Bearer, BearerFormat = "JWT")]
    [OpenApiRequestBody("application/json", typeof(Request))]
    [OpenApiResponseWithBody(HttpStatusCode.OK, "application/json", typeof(MyResponse))]
    public async Task<IActionResult> Run(
        [HttpTrigger(AuthorizationLevel.Anonymous, "post", Route = "my-route")]
        HttpRequest req,
        CancellationToken cancellationToken)
    {
        var request = await req.ReadFromJsonAsync<Request>(cancellationToken);
        
        if (request is null)
            return new BadRequestObjectResult("Invalid request body");

        var command = new MyCommand(/* map from request */);
        
        var result = await handler.Handle(command, cancellationToken);

        if (result.IsFailure)
            return CustomResults.Problem(result);

        return new OkObjectResult(result.Value);
    }
}
```

### Template for Public Endpoint

Same as above but without:
```csharp
[OpenApiSecurity("bearer_auth", ...)]
```

---

## 🧪 Testing

### Manual Testing with Swagger

1. Start the Functions project (F5)
2. Navigate to `http://localhost:7071/api/swagger/ui`
3. Test endpoints directly in the browser

### Integration Testing

```bash
# Register
curl -X POST http://localhost:7071/api/users/register \
  -H "Content-Type: application/json" \
  -d '{"email":"test@test.com","username":"testuser","password":"Test123!"}'

# Login
curl -X POST http://localhost:7071/api/users/login \
  -H "Content-Type: application/json" \
  -d '{"email":"test@test.com","password":"Test123!"}'

# Get User (with token)
curl -X GET http://localhost:7071/api/users/{id} \
  -H "Authorization: Bearer eyJhbG..."
```

---

## 📦 Dependencies

| Package | Purpose |
|---------|---------|
| `Microsoft.Azure.Functions.Worker` | Functions runtime |
| `Microsoft.Azure.Functions.Worker.Extensions.Http.AspNetCore` | ASP.NET Core integration |
| `Microsoft.Azure.Functions.Worker.Extensions.OpenApi` | OpenAPI/Swagger |
| `Microsoft.IdentityModel.Tokens` | JWT validation |
| `System.IdentityModel.Tokens.Jwt` | JWT handling |

---

## ⚙️ Configuration

### local.settings.json

```json
{
  "IsEncrypted": false,
  "Values": {
    "AzureWebJobsStorage": "UseDevelopmentStorage=true",
    "FUNCTIONS_WORKER_RUNTIME": "dotnet-isolated",
    "Jwt:Secret": "super-secret-key-for-local-development-only-123456789",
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

## 🚀 Running Locally

```bash
# Navigate to Functions project
cd src/Functions

# Run the function app
func start

# Or with Visual Studio
# Press F5 with Functions project as startup
```

**Default URL:** `http://localhost:7071`
