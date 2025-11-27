# Quick Reference Card - File Creation Checklist

Print this and check off as you rebuild next week!

## Phase 1: Directories
- [ ] backend/
- [ ] backend/TaskManager.Api/
- [ ] backend/TaskManager.Core/
- [ ] frontend/src/components/
- [ ] frontend/src/api/
- [ ] k8s/
- [ ] .github/workflows/

## Phase 2-3: Backend Core & Database
- [ ] backend/TaskManager.Core/Task.cs
- [ ] backend/TaskManager.Core/TaskDto.cs
- [ ] backend/TaskManager.Core/TaskManager.Core.csproj
- [ ] backend/TaskManager.Api/Data/TaskManagerContext.cs
- [ ] backend/TaskManager.Api/appsettings.json
- [ ] backend/TaskManager.Api/TaskManager.Api.csproj

## Phase 4-5: Backend Services & Controllers
- [ ] backend/TaskManager.Api/Services/ITaskService.cs
- [ ] backend/TaskManager.Api/Services/TaskService.cs
- [ ] backend/TaskManager.Api/Services/IAuthService.cs
- [ ] backend/TaskManager.Api/Services/AuthService.cs
- [ ] backend/TaskManager.Api/Controllers/TasksController.cs
- [ ] backend/TaskManager.Api/Controllers/AuthController.cs
- [ ] backend/TaskManager.Api/Controllers/HealthController.cs

## Phase 6-7: Backend Program & Docker
- [ ] backend/TaskManager.Api/Program.cs
- [ ] backend/Dockerfile
- [ ] backend/TaskManager.sln

## Phase 8: Frontend
- [ ] frontend/src/api/tasks.js
- [ ] frontend/src/components/TaskList.vue
- [ ] frontend/src/App.vue
- [ ] frontend/src/main.js
- [ ] frontend/index.html
- [ ] frontend/package.json
- [ ] frontend/vite.config.js
- [ ] frontend/.gitignore
- [ ] frontend/Dockerfile

## Phase 9: Docker Compose
- [ ] docker-compose.yml

## Phase 10: Kubernetes
- [ ] k8s/app.yaml
- [ ] k8s/security.yaml

## Phase 11: CI/CD
- [ ] .github/workflows/build-deploy.yml
- [ ] .github/workflows/code-quality.yml

## Phase 12-13: Documentation & Config
- [ ] README.md
- [ ] QUICK_START.md
- [ ] API_DOCUMENTATION.md
- [ ] DEPLOYMENT_GUIDE.md
- [ ] IMPLEMENTATION_SUMMARY.md
- [ ] .env.example
- [ ] .gitignore

## Total Files to Create: ~40

---

## File Size Reference

| File | Size | Priority |
|------|------|----------|
| Program.cs | ~80 lines | HIGH - Core setup |
| TaskService.cs | ~70 lines | HIGH - Business logic |
| TaskList.vue | ~180 lines | HIGH - Main UI |
| app.yaml | ~250 lines | MEDIUM - K8s deployment |
| Tasks Controller | ~100 lines | HIGH - API endpoints |
| Docker files | ~30 lines each | HIGH - Containerization |
| docker-compose.yml | ~50 lines | HIGH - Local dev |

---

## Key File Dependencies

```
Program.cs
    ↓
    ├→ appsettings.json (config)
    ├→ TaskManagerContext.cs (data)
    ├→ Services/* (business logic)
    └→ Controllers/* (API endpoints)

Tasks API
    ↓
    └→ frontend/src/api/tasks.js

frontend/src/api/tasks.js
    ↓
    └→ TaskList.vue (component)

Dockerfile (backend)
    ↓
    └→ docker-compose.yml

docker-compose.yml
    ↓
    └→ k8s/app.yaml (reference)
```

---

## Code Snippets to Remember

### Service Registration (Program.cs)
```csharp
builder.Services.AddScoped<ITaskService, TaskService>();
builder.Services.AddScoped<IAuthService, AuthService>();
```

### Controller Error Handling Pattern
```csharp
try {
    var result = await _service.MethodAsync();
    return Ok(result);
} catch (KeyNotFoundException) {
    return NotFound(new { error = "Not found" });
} catch (Exception ex) {
    _logger.LogError(ex, "Error message");
    return StatusCode(500, new { error = "Internal server error" });
}
```

### Vue API Call Pattern
```javascript
async function request(endpoint, options = {}) {
    const token = await getToken();
    const response = await fetch(`${API_BASE_URL}${endpoint}`, {
        ...options,
        headers: {
            'Authorization': `Bearer ${token}`,
            'Content-Type': 'application/json',
            ...options.headers
        }
    });
    if (!response.ok) throw new Error(...);
    return response.json();
}
```

### Entity Configuration (DbContext)
```csharp
modelBuilder.Entity<Task>(entity => {
    entity.HasKey(e => e.Id);
    entity.Property(e => e.Title).IsRequired().HasMaxLength(255);
});
```

### JWT Setup (Program.cs)
```csharp
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options => {
        options.TokenValidationParameters = new TokenValidationParameters {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey)),
            ValidateIssuer = false,
            ValidateAudience = false,
            ValidateLifetime = true
        };
    });
```

---

## Env Variables to Configure

### Backend (appsettings.json)
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=TaskManagerDb;User Id=sa;Password=YourPassword;TrustServerCertificate=true;"
  },
  "JwtSettings": {
    "SecretKey": "your-secret-key-minimum-32-characters-long"
  },
  "CorsOrigins": [
    "http://localhost:3000",
    "http://localhost:5173"
  ]
}
```

### Frontend (.env.local)
```
VITE_API_URL=http://localhost:5000/api
```

### Docker Compose (.env)
```
SA_PASSWORD=P@ssw0rd123!
JWT_SECRET=your-secret-key-minimum-32-characters-long
```

---

## NuGet Packages to Add

Run in backend folder:
```bash
dotnet add package Microsoft.EntityFrameworkCore
dotnet add package Microsoft.EntityFrameworkCore.SqlServer
dotnet add package Microsoft.AspNetCore.Authentication.JwtBearer
dotnet add package System.IdentityModel.Tokens.Jwt
dotnet add package Serilog.AspNetCore
dotnet add package Swashbuckle.AspNetCore
```

---

## npm Packages to Add

Run in frontend folder:
```bash
npm install vue@^3.3.4
npm install -D @vitejs/plugin-vue@^4.3.4
npm install -D vite@^4.4.9
```

---

## Build Order for Next Time

**Don't skip steps - this order matters!**

1. ✅ Create directories
2. ✅ Domain model (Task.cs)
3. ✅ DTOs (TaskDto.cs)
4. ✅ Database context (TaskManagerContext.cs)
5. ✅ Service interfaces & implementations
6. ✅ Controllers
7. ✅ Program.cs setup (most important!)
8. ✅ Backend Dockerfile
9. ✅ Frontend components & API client
10. ✅ Frontend config (package.json, vite.config.js)
11. ✅ Frontend Dockerfile
12. ✅ docker-compose.yml
13. ✅ Kubernetes manifests
14. ✅ GitHub Actions workflows
15. ✅ Documentation

---

## Testing Each Phase

| Phase | Test Command |
|-------|--------------|
| After Phase 6 | `dotnet build backend/` |
| After Phase 7 | `docker build backend/` |
| After Phase 8 | `npm run build` (from frontend/) |
| After Phase 9 | `docker-compose up` |
| After Phase 10 | `kubectl apply --dry-run=client -f k8s/` |

---

## Common Mistakes to Avoid

- ❌ Hardcoding connection string (use appsettings.json)
- ❌ Logging only on errors (log normal operations too)
- ❌ Forgetting CORS setup (API won't work from frontend)
- ❌ Missing health checks (container won't know if healthy)
- ❌ Creating files in wrong directories (follow structure exactly)
- ❌ Using localhost in Kubernetes (use service names)
- ❌ Not setting resource limits (pods won't schedule)
- ❌ Storing secrets in code (use Kubernetes Secrets)
- ❌ Missing error handling (500 errors aren't helpful)
- ❌ No database migrations (schema won't be created)

---

## Time Estimates

| Phase | Time | Can Skip? |
|-------|------|----------|
| 1-7 (Backend) | 60 min | NO |
| 8-9 (Frontend + Docker) | 35 min | NO |
| 10-11 (K8s + CI/CD) | 35 min | YES (for learning) |
| 12-13 (Docs + Config) | 25 min | YES (if rushed) |

---

**Print this card and keep it next to you while building!** 📇
