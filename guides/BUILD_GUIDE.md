# Cloud Task Manager - Build Guide
## Step-by-Step Reproduction Guide for Learning

This guide shows EXACTLY what was built, in what order, and WHERE each file/change was made. Use this to rebuild from scratch in similar projects.

---

## 📋 Phase 1: Project Structure & Foundation (5 min)

### Step 1.1: Create Directory Structure
```
Create these directories:
├── backend/
│   ├── TaskManager.Api/
│   ├── TaskManager.Core/
├── frontend/
│   ├── src/
│   │   ├── components/
│   │   ├── api/
├── k8s/
├── .github/
│   └── workflows/
```

**Location**: Root and nested folders
**Why**: Organizes code by logical layers (backend, frontend, infrastructure, CI/CD)

---

## 🔷 Phase 2: Backend (.NET) - Core Domain (10 min)

### Step 2.1: Create Core Model
**File**: `backend/TaskManager.Core/Task.cs`
**Contains**:
- Class: `Task` with properties (Id, Title, Description, IsCompleted, CreatedAt, UpdatedAt)
- Data Annotations: `[Key]`, `[Required]`, `[StringLength]`
- Purpose: Database entity

**Key Elements**:
```
- Guid Id (primary key)
- string Title (required, max 255 chars)
- string Description (optional, max 2000 chars)
- bool IsCompleted
- DateTime CreatedAt/UpdatedAt
```

### Step 2.2: Create DTOs (Data Transfer Objects)
**File**: `backend/TaskManager.Core/TaskDto.cs`
**Contains**:
- `CreateTaskDto` - for POST requests
- `UpdateTaskDto` - for PUT requests
- `TaskResponseDto` - for responses
**Why**: Separate input/output contracts from domain model

**Validation**:
- Use `[Required]`, `[StringLength]` with error messages
- Keeps validation rules server-side

### Step 2.3: Create Project Files
**Files**:
- `backend/TaskManager.Core/TaskManager.Core.csproj` - Class library project
- `backend/TaskManager.Api/TaskManager.Api.csproj` - Web API project

**NuGet Packages needed**:
- Core: `System.ComponentModel.Annotations`
- API: `Microsoft.EntityFrameworkCore`, `Microsoft.EntityFrameworkCore.SqlServer`, `Microsoft.AspNetCore.Authentication.JwtBearer`, `Serilog.AspNetCore`, `Swashbuckle.AspNetCore`

**Key**: Target framework = `net8.0`

---

## 🔶 Phase 3: Backend - Database & Data Access (10 min)

### Step 3.1: Create Entity Framework DbContext
**File**: `backend/TaskManager.Api/Data/TaskManagerContext.cs`
**Contains**:
- Class: `TaskManagerContext : DbContext`
- `DbSet<Task> Tasks` property
- `OnModelCreating()` - configure entity mappings

**Configuration**:
```
- Primary Key: Id
- Title: Required, max 255
- Description: max 2000
- Timestamps: Default to GETUTCDATE()
```

### Step 3.2: Create Configuration File
**File**: `backend/TaskManager.Api/appsettings.json`
**Contains**:
- ConnectionStrings
- CorsOrigins array
- JwtSettings (SecretKey)
- Logging configuration

**Key values**:
```json
"ConnectionStrings": { "DefaultConnection": "Server=sqlserver;..." }
"CorsOrigins": ["http://localhost:3000", "http://localhost:5173"]
"JwtSettings": { "SecretKey": "your-secret-key-min-32-chars" }
```

---

## 🟡 Phase 4: Backend - Services Layer (15 min)

### Step 4.1: Create Task Service Interface
**File**: `backend/TaskManager.Api/Services/ITaskService.cs`
**Methods**:
- `GetAllTasksAsync()` - returns IEnumerable<TaskResponseDto>
- `GetTaskByIdAsync(Guid id)` - returns TaskResponseDto
- `CreateTaskAsync(CreateTaskDto dto)` - returns TaskResponseDto
- `UpdateTaskAsync(Guid id, UpdateTaskDto dto)` - returns TaskResponseDto
- `DeleteTaskAsync(Guid id)` - returns bool

**Why**: Interface-based design allows dependency injection

### Step 4.2: Implement Task Service
**File**: `backend/TaskManager.Api/Services/TaskService.cs`
**Implement**:
- All methods from ITaskService
- Error handling with try-catch
- Logging at each operation with ILogger<TaskService>
- DTO mapping helper method

**Exception handling**:
- Throw `KeyNotFoundException` when task not found
- Let DbContext exceptions propagate to controller

### Step 4.3: Create Auth Service Interface
**File**: `backend/TaskManager.Api/Services/IAuthService.cs`
**Method**:
- `GenerateToken(string userId)` - returns string (JWT token)

### Step 4.4: Implement Auth Service
**File**: `backend/TaskManager.Api/Services/AuthService.cs`
**Implement**:
- JWT token generation using `System.IdentityModel.Tokens.Jwt`
- SymmetricSecurityKey from JWT secret
- Claims with user ID
- 1-hour expiration
- Logging for token generation

**Key algorithm**: HmacSha256

---

## 🔵 Phase 5: Backend - Controllers (15 min)

### Step 5.1: Create Tasks Controller
**File**: `backend/TaskManager.Api/Controllers/TasksController.cs`
**Endpoints**:
- `GET /api/tasks` → `GetAll()`
- `GET /api/tasks/{id}` → `GetById(Guid id)`
- `POST /api/tasks` → `Create(CreateTaskDto dto)`
- `PUT /api/tasks/{id}` → `Update(Guid id, UpdateTaskDto dto)`
- `DELETE /api/tasks/{id}` → `Delete(Guid id)`

**Response types**:
- 200 OK with object
- 201 Created with Location header
- 204 No Content (delete)
- 400 Bad Request (validation)
- 404 Not Found
- 500 Internal Server Error

**Error handling**: Try-catch blocks with logging

### Step 5.2: Create Auth Controller
**File**: `backend/TaskManager.Api/Controllers/AuthController.cs`
**Endpoint**:
- `POST /api/auth/token` → `GetToken()`

**Response**: `{ token, expiresIn }`

### Step 5.3: Create Health Controller
**File**: `backend/TaskManager.Api/Controllers/HealthController.cs`
**Endpoint**:
- `GET /healthz` → returns `{ status, timestamp }`

**Why**: Used by container orchestration for liveness probes

---

## 🟢 Phase 6: Backend - Program Setup (10 min)

### Step 6.1: Create Program.cs
**File**: `backend/TaskManager.Api/Program.cs`
**Configure**:

1. **Logging**: Serilog with console output
2. **Services**: Add to DI container
   - `AddControllers()`
   - `AddEndpointsApiExplorer()`
   - `AddSwaggerGen()`
3. **Database**: `AddDbContext<TaskManagerContext>` with UseSqlServer
4. **CORS**: `AddCors()` with policy "AllowFrontend"
5. **Authentication**: `AddAuthentication()` with JWT Bearer
   - Configure `TokenValidationParameters`
6. **DI**: Register services
   - `AddScoped<ITaskService, TaskService>`
   - `AddScoped<IAuthService, AuthService>`

**Middleware pipeline**:
```
1. Database migration on startup
2. Swagger (development only)
3. HTTPS redirection
4. CORS
5. Authentication
6. Authorization
7. Map controllers
```

---

## 🟣 Phase 7: Backend - Docker (5 min)

### Step 7.1: Create Dockerfile (Multi-stage)
**File**: `backend/Dockerfile`
**Stages**:

1. **Build stage**:
   - Base: `mcr.microsoft.com/dotnet/sdk:8.0`
   - Copy .csproj files
   - Restore packages
   - Build in Release mode

2. **Publish stage**:
   - Use build stage
   - Publish to /app/publish

3. **Runtime stage**:
   - Base: `mcr.microsoft.com/dotnet/aspnet:8.0`
   - Copy published files
   - Set `ASPNETCORE_URLS=http://+:5000`
   - Expose port 5000
   - Add HEALTHCHECK command
   - Entry point: `dotnet TaskManager.Api.dll`

**Size optimization**: Multi-stage reduces final image from ~900MB to ~150MB

---

## ⚪ Phase 8: Frontend (Vue 3) (15 min)

### Step 8.1: Create API Client
**File**: `frontend/src/api/tasks.js`
**Functions**:
- `getToken()` - Get JWT or generate new one
- `request()` - Wrapper for all API calls with auth header
- `getTasks()` - GET /api/tasks
- `getTask(id)` - GET /api/tasks/{id}
- `createTask(title, description)` - POST
- `updateTask(id, updates)` - PUT
- `deleteTask(id)` - DELETE

**Key features**:
- Stores token in localStorage
- Auto-attaches Authorization header
- Error handling with meaningful messages
- Reads `VITE_API_URL` from env

### Step 8.2: Create Task List Component
**File**: `frontend/src/components/TaskList.vue`
**Structure**:
- `<template>`: Task list UI with form
- `<script>`: Vue 3 composition API with refs and lifecycle
- `<style scoped>`: Responsive CSS

**Features**:
- Form to create tasks
- List rendering with v-for
- Task completion toggle
- Delete button with confirmation
- Error display
- Loading state

**State management**:
```
- tasks[] - array of tasks
- loading - boolean
- error - string
- newTitle, newDescription - form inputs
```

### Step 8.3: Create Root Component
**File**: `frontend/src/App.vue`
**Contains**:
- Header with title and tagline
- Main container for TaskList
- Footer with copyright
- Global CSS with gradient background

**Styling**:
- Gradient background (purple to pink)
- Responsive design with media queries
- Modern typography

### Step 8.4: Create Entry Point
**File**: `frontend/src/main.js`
**Simple bootstrap**:
```javascript
import { createApp } from 'vue'
import App from './App.vue'
createApp(App).mount('#app')
```

### Step 8.5: Create HTML Template
**File**: `frontend/index.html`
**Contains**:
- Meta tags for viewport and charset
- Favicon link (placeholder)
- Root div with id="app"
- Script tag pointing to main.js

### Step 8.6: Create Package.json
**File**: `frontend/package.json`
**Dependencies**:
- vue: ^3.3.4

**DevDependencies**:
- @vitejs/plugin-vue: ^4.3.4
- vite: ^4.4.9

**Scripts**:
- `dev`: vite
- `build`: vite build
- `preview`: vite preview

### Step 8.7: Create Vite Config
**File**: `frontend/vite.config.js`
**Configure**:
- Plugin: @vitejs/plugin-vue
- Server: port 3000, host 0.0.0.0, strict port false
- Build: dist folder, sourcemap false, terser minify

### Step 8.8: Create Frontend .gitignore
**File**: `frontend/.gitignore`
```
.env.local
dist/
node_modules/
```

### Step 8.9: Create Frontend Dockerfile
**File**: `frontend/Dockerfile`
**Stages**:

1. **Builder**:
   - Base: `node:20-alpine`
   - Copy package files
   - npm ci
   - npm run build → produces dist/

2. **Runtime**:
   - Base: `node:20-alpine`
   - Copy dist/ from builder
   - Install serve package globally
   - Set VITE_API_URL env var
   - Expose 3000
   - HEALTHCHECK: wget to localhost:3000
   - CMD: serve -s dist -l 3000

---

## 🌐 Phase 9: Infrastructure - Docker Compose (10 min)

### Step 9.1: Create docker-compose.yml
**File**: `docker-compose.yml`
**Services**:

1. **sqlserver**:
   - Image: mcr.microsoft.com/mssql/server:2022-latest
   - Port: 1433
   - Env: SA_PASSWORD, ACCEPT_EULA=Y
   - Volume: sqlserver_data
   - Healthcheck: sqlcmd query

2. **api**:
   - Build from ./backend/Dockerfile
   - Depends on: sqlserver (service_healthy)
   - Port: 5000
   - Env: Connection string, JWT secret
   - Healthcheck: curl /healthz

3. **frontend**:
   - Build from ./frontend/Dockerfile
   - Depends on: api
   - Port: 3000
   - Env: VITE_API_URL=http://api:5000/api
   - Healthcheck: wget localhost:3000

**Networks**: All services on task-manager bridge network
**Volumes**: Named volume for database persistence

---

## ☸️ Phase 10: Kubernetes Manifests (20 min)

### Step 10.1: Create Main K8s Manifest
**File**: `k8s/app.yaml`
**Resources** (in order):

1. **Namespace**: task-manager
2. **ConfigMap**: app-config (environment vars)
3. **Secret**: db-credentials (SA password, JWT secret)
4. **StatefulSet**: sqlserver
   - 1 replica
   - Persistent volume claim (10Gi)
   - Health checks
   - Resource limits: 512Mi-1Gi memory, 250m-500m CPU
5. **Service**: sqlserver (headless ClusterIP)
6. **Deployment**: api
   - 3 replicas
   - Image: your-registry/task-manager-api:latest
   - Health checks (liveness/readiness)
   - Resource limits: 256Mi-512Mi, 100m-500m CPU
   - Env from ConfigMap + Secret
7. **Service**: api (ClusterIP 5000)
8. **HorizontalPodAutoscaler**: api
   - Min: 2, Max: 10 replicas
   - Trigger: 70% CPU average
9. **Deployment**: frontend
   - 2 replicas
   - Image: your-registry/task-manager-frontend:latest
   - Health checks
   - Resource limits: 128Mi-256Mi, 50m-250m CPU
10. **Service**: frontend (LoadBalancer on port 80)
11. **HorizontalPodAutoscaler**: frontend
    - Min: 1, Max: 5 replicas
    - Trigger: 80% CPU average

**Key concepts**:
- All resources in task-manager namespace
- Secrets for sensitive data
- ConfigMap for non-sensitive config
- StatefulSet for database (persistent)
- Deployments for stateless services
- HPA for auto-scaling
- Resource requests/limits for scheduling

### Step 10.2: Create Security Manifest
**File**: `k8s/security.yaml`
**Resources**:

1. **NetworkPolicy**: task-manager-netpol
   - Allow ingress from same namespace
   - Allow egress to same namespace + DNS

2. **PodDisruptionBudget**: api-pdb
   - Min available: 1

3. **PodDisruptionBudget**: frontend-pdb
   - Min available: 1

**Why**: 
- NetworkPolicy: Isolates traffic
- PDB: Ensures availability during cluster updates

---

## 🔄 Phase 11: CI/CD - GitHub Actions (15 min)

### Step 11.1: Create Build & Deploy Workflow
**File**: `.github/workflows/build-deploy.yml`
**Jobs**:

1. **test-backend**:
   - Runs on: ubuntu-latest
   - Services: SQL Server test container
   - Steps:
     - Checkout
     - Setup .NET 8
     - Restore
     - Build
     - Test

2. **build-backend**:
   - Needs: test-backend
   - If: push to main
   - Steps:
     - Checkout
     - Setup Docker Buildx
     - Login to registry (GHCR)
     - Extract metadata
     - Build and push API image

3. **build-frontend**:
   - Steps:
     - Checkout
     - Setup Node.js 20
     - Install dependencies
     - Build
     - Upload artifact
     - Setup Docker Buildx
     - Login to registry
     - Extract metadata
     - Build and push frontend image

4. **security-scan**:
   - Run Trivy vulnerability scanner
   - Upload SARIF to GitHub Security

**Triggers**: on push to main/develop, on PR to main

### Step 11.2: Create Code Quality Workflow
**File**: `.github/workflows/code-quality.yml`
**Jobs**:

1. **dotnet-quality**:
   - Build .NET project in Release mode

2. **code-style**:
   - Setup Node
   - Run frontend build

**Triggers**: on push and PR

---

## 📚 Phase 12: Documentation (20 min)

### Step 12.1: Create Main README
**File**: `README.md`
**Sections**:
- Project title and tech stack
- Features (Minimal, Stable, Secure, Scalable)
- Quick Start (Docker Compose + local)
- API Endpoints table
- Kubernetes Deployment steps
- Configuration reference
- Security Features list
- Testing info
- CI/CD explanation
- Database migrations
- Performance metrics
- Monitoring
- File structure
- License and contributing

### Step 12.2: Create Quick Start Guide
**File**: `QUICK_START.md`
**Sections**:
- Prerequisites
- Option 1: Docker Compose (recommended)
- Option 2: Local development
- Option 3: Kubernetes
- Testing procedures
- Configuration
- Troubleshooting
- Tips and next steps

### Step 12.3: Create API Documentation
**File**: `API_DOCUMENTATION.md`
**Sections**:
- Base URL
- Authentication (/auth/token endpoint)
- All endpoints with:
  - HTTP method
  - Path
  - Request body example
  - Response examples (success + errors)
- Rate limiting info
- cURL and JavaScript examples
- Swagger link

### Step 12.4: Create Deployment Guide
**File**: `DEPLOYMENT_GUIDE.md`
**Sections**:
- Production checklist (security, config, DB, K8s)
- Step-by-step deployment
- Scaling options
- Monitoring setup
- Troubleshooting
- Backup & recovery
- Disaster recovery
- Cost optimization

### Step 12.5: Create Implementation Summary
**File**: `IMPLEMENTATION_SUMMARY.md`
**Sections**:
- Architecture overview
- Project structure
- Features implemented (minimal/stable/secure/scalable)
- API endpoints table
- Deployment options
- Security checklist
- Performance metrics
- Testing info
- Files created (organized by component)
- Next steps
- Success criteria

---

## 📄 Phase 13: Configuration & Root Files (5 min)

### Step 13.1: Create .env.example
**File**: `.env.example`
**Contains**:
- Frontend env vars (VITE_API_URL)
- Backend env vars (commented, for reference)

### Step 13.2: Create .gitignore
**File**: `.gitignore`
**Ignore**:
- Backend: bin/, obj/, .vs/, *.user files
- Frontend: dist/, node_modules/, .env.local
- General: .env, *.key, *.pem, logs, IDE files, .DS_Store

### Step 13.3: Create Solution File
**File**: `backend/TaskManager.sln`
**Contains**:
- Project references to both TaskManager.Api and TaskManager.Core
- Solution configurations (Debug, Release)

---

## 🎯 Build Sequence Summary

| Phase | Component | Time | Files Created |
|-------|-----------|------|---------------|
| 1 | Directories | 5 min | (no files) |
| 2 | Backend Domain | 10 min | Task.cs, TaskDto.cs, .csproj files |
| 3 | Database Layer | 10 min | TaskManagerContext.cs, appsettings.json |
| 4 | Services | 15 min | Interfaces + implementations |
| 5 | Controllers | 15 min | 3 controllers (Tasks, Auth, Health) |
| 6 | Program Setup | 10 min | Program.cs (DI, middleware, auth) |
| 7 | Backend Docker | 5 min | Dockerfile (multi-stage) |
| 8 | Frontend Vue | 15 min | Components, API client, config |
| 9 | Docker Compose | 10 min | docker-compose.yml |
| 10 | Kubernetes | 20 min | app.yaml, security.yaml |
| 11 | CI/CD | 15 min | 2 GitHub Actions workflows |
| 12 | Documentation | 20 min | 5 markdown files + example |
| 13 | Root Config | 5 min | .gitignore, .env.example, .sln |

**Total Time**: ~155 minutes (~2.5 hours)

---

## 🔑 Key Design Patterns Used

### 1. **Layered Architecture**
- **Data Layer**: TaskManagerContext (EF Core)
- **Service Layer**: TaskService (business logic)
- **API Layer**: Controllers (HTTP endpoints)
- **Presentation Layer**: Vue components

### 2. **Dependency Injection**
- All services registered in Program.cs
- Injected via constructor in controllers/services
- Enables testing and loose coupling

### 3. **DTO Pattern**
- Separate DTOs for input (CreateTaskDto), output (TaskResponseDto)
- Decouples API contract from domain model
- Allows for validation at boundary

### 4. **Repository Pattern (Implicit)**
- Entity Framework Core acts as repository
- QueryableDbSet allows flexible queries
- Transaction handling built-in

### 5. **Service Locator (Anti-pattern Avoided)**
- No static instances or singletons
- Everything injectable

### 6. **Error Handling**
- Try-catch at controller level
- Logging at service level
- Meaningful HTTP status codes
- Structured error responses

---

## 🛠️ Technology Choices Explained

| Choice | Why |
|--------|-----|
| .NET 8 | Latest LTS, high performance, open-source |
| Vue 3 | Modern, lightweight, easy to learn |
| SQL Server | Enterprise-grade, reliable |
| Entity Framework Core | ORM, no SQL injection, migrations |
| JWT | Stateless auth, scalable, standard |
| Docker | Standardized deployment, isolation |
| Kubernetes | Cloud-native, auto-scaling, HA |
| GitHub Actions | Built-in CI/CD, free for public repos |
| Vite | Fast bundler, instant HMR |

---

## 📌 Critical Dependencies

### Backend (NuGet)
```
Microsoft.EntityFrameworkCore (EF Core data access)
Microsoft.EntityFrameworkCore.SqlServer (SQL Server provider)
Microsoft.AspNetCore.Authentication.JwtBearer (JWT auth)
System.IdentityModel.Tokens.Jwt (JWT token creation)
Serilog.AspNetCore (structured logging)
Swashbuckle.AspNetCore (Swagger/OpenAPI)
```

### Frontend (npm)
```
vue@^3.3.4 (UI framework)
@vitejs/plugin-vue (Vite Vue support)
vite@^4.4.9 (Build tool)
```

### Container
```
mcr.microsoft.com/dotnet/sdk:8.0 (build)
mcr.microsoft.com/dotnet/aspnet:8.0 (runtime)
node:20-alpine (frontend build)
mcr.microsoft.com/mssql/server:2022-latest (database)
```

---

## 🔐 Security Implementation Order

1. **Input Validation** (DTOs with DataAnnotations)
2. **Authentication** (JWT in appsettings + Program.cs)
3. **Authorization** (Bearer token requirement)
4. **CORS** (restricted origins in Program.cs)
5. **HTTPS** (support via TLS termination)
6. **Secrets** (Kubernetes Secret resource)
7. **Network Isolation** (NetworkPolicy)
8. **Logging** (audit trail via Serilog)

---

## 📊 Testing Strategy

### Backend Tests
- Unit: Service methods
- Integration: Database + API endpoints
- E2E: Full request cycle

**Location**: Would be in `backend/TaskManager.Tests/`

### Frontend Tests
- Unit: Component logic
- Integration: API client calls
- E2E: Selenium/Playwright

**Location**: Would be in `frontend/__tests__/`

### CI/CD Testing
- Automated on every push
- Blocks merge if tests fail
- Vulnerability scan before deploy

---

## ✅ Verification Checklist

After rebuilding, verify:

- [ ] All directories created correctly
- [ ] Backend compiles: `dotnet build backend/`
- [ ] Frontend builds: `npm install && npm run build` (from frontend/)
- [ ] Docker images build: `docker-compose build`
- [ ] Services start: `docker-compose up`
- [ ] Frontend accessible: http://localhost:3000
- [ ] API accessible: http://localhost:5000
- [ ] Swagger UI works: http://localhost:5000/swagger
- [ ] Can create/read/update/delete tasks
- [ ] Kubernetes manifests validate: `kubectl apply --dry-run=client -f k8s/`

---

## 🚀 Next Week: Building Similar App

**Use this sequence**:
1. Start with Phase 1-2 (domain model)
2. Phase 3-6 (backend complete)
3. Phase 8 (frontend)
4. Phase 9 (Docker Compose local)
5. Phase 10-11 (K8s + CI/CD as needed)
6. Phase 12-13 (docs + config)

**Time estimate**: 2-3 hours for similar complexity

---

## 💡 Lessons & Best Practices

1. **Start simple**: Get core CRUD working before adding complexity
2. **Separate concerns**: Business logic ≠ HTTP handling
3. **Configuration**: Use appsettings.json, not hardcoding
4. **Logging**: Add from the start, not as afterthought
5. **Error handling**: Think about failure cases early
6. **Documentation**: Write as you build, not at end
7. **Testing**: Easier to add tests with DI setup
8. **Docker**: Build for cloud from day 1
9. **Security**: Validate input, authenticate requests, limit access
10. **Monitoring**: Health checks enable auto-recovery

---

**This guide is your blueprint. Print it, bookmark it, follow it step-by-step!** 📋
