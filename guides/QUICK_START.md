# Quick Start Guide

## 📋 Prerequisites

- **Docker & Docker Compose** (for local development)
  - OR: .NET 8 SDK + Node.js 20 + SQL Server (for manual setup)
- **Git**
- **kubectl** (for Kubernetes deployment)

## 🚀 Get Running in 5 Minutes

### Option 1: Docker Compose (Recommended)

```bash
# 1. Clone and navigate
git clone <repo-url>
cd minimal-cloud-task-manager

# 2. Start all services
docker-compose up --build

# 3. Wait for services to start (~30 seconds)
# 4. Open browser
#    Frontend: http://localhost:3000
#    API Docs: http://localhost:5000/swagger

# 5. Stop services
docker-compose down
```

**First time only**: Database will initialize automatically.

### Option 2: Local Development

#### Backend Setup

```bash
cd backend/TaskManager.Api

# Restore packages
dotnet restore

# Run migrations (requires SQL Server running locally)
dotnet ef database update

# Start API
dotnet run

# API available at: http://localhost:5000
# Swagger UI: http://localhost:5000/swagger
```

#### Frontend Setup (in new terminal)

```bash
cd frontend

# Install dependencies
npm install

# Start dev server
npm run dev

# Frontend available at: http://localhost:3000
```

---

## 🐳 Docker Compose Reference

### Common Commands

```bash
# Start services
docker-compose up

# Start in background
docker-compose up -d

# Stop services
docker-compose down

# View logs
docker-compose logs -f

# Rebuild images
docker-compose up --build

# Remove all volumes (resets database)
docker-compose down -v
```

### Access Services

- **Frontend**: http://localhost:3000
- **API**: http://localhost:5000
- **API Docs**: http://localhost:5000/swagger
- **Database**: localhost:1433 (SQL Server)

### Default Credentials

- **Database User**: sa
- **Database Password**: P@ssw0rd123!

---

## ☸️ Kubernetes Deployment

### Prerequisites

```bash
# Check kubectl is installed
kubectl version --client

# Ensure cluster is running
kubectl cluster-info
```

### Deploy Application

```bash
# 1. Update image registry in k8s/app.yaml (lines with "your-registry")

# 2. Apply manifests
kubectl apply -f k8s/app.yaml
kubectl apply -f k8s/security.yaml

# 3. Verify deployment
kubectl get pods -n task-manager
kubectl get svc -n task-manager

# 4. Access application
kubectl port-forward -n task-manager svc/frontend 8080:80
# Then open: http://localhost:8080

# 5. View logs
kubectl logs -n task-manager deployment/api -f
```

### Scaling

```bash
# View autoscaling status
kubectl get hpa -n task-manager

# Manually scale
kubectl scale deployment/api -n task-manager --replicas=5
```

---

## 🧪 Testing the Application

### Manual Testing

1. **Create Task**
   - Click "Add Task" button
   - Enter title and description
   - Click "Add Task"

2. **Complete Task**
   - Check the checkbox next to task
   - Task will be marked as completed

3. **Delete Task**
   - Click "Delete" button
   - Confirm deletion

### API Testing with cURL

```bash
# Get token
TOKEN=$(curl -s -X POST http://localhost:5000/api/auth/token \
  -H "Content-Type: application/json" \
  -d '{"userId":"test-user"}' | jq -r '.token')

# Create task
curl -X POST http://localhost:5000/api/tasks \
  -H "Authorization: Bearer $TOKEN" \
  -H "Content-Type: application/json" \
  -d '{"title":"Test Task","description":"Testing API"}'

# List tasks
curl -H "Authorization: Bearer $TOKEN" \
  http://localhost:5000/api/tasks

# Get health
curl http://localhost:5000/healthz
```

---

## 🔧 Configuration

### Frontend Environment

Create `frontend/.env.local`:
```
VITE_API_URL=http://localhost:5000/api
```

### Backend Configuration

Update `backend/TaskManager.Api/appsettings.Development.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=TaskManagerDb;User Id=sa;Password=YourPassword;TrustServerCertificate=true;"
  },
  "JwtSettings": {
    "SecretKey": "your-very-long-secret-key-min-32-chars-for-production"
  }
}
```

---

## 📊 Monitoring

### View Logs

**Docker Compose**:
```bash
docker-compose logs -f api
docker-compose logs -f frontend
docker-compose logs -f sqlserver
```

**Kubernetes**:
```bash
kubectl logs -n task-manager deployment/api -f
kubectl logs -n task-manager deployment/frontend -f
```

### Health Check

```bash
curl http://localhost:5000/healthz

# Response:
# {"status":"healthy","timestamp":"2025-01-15T10:30:00Z"}
```

---

## 🐛 Troubleshooting

### Port Already in Use

```bash
# Find process using port 3000
lsof -i :3000
kill -9 <PID>

# Or change port in docker-compose.yml or vite.config.js
```

### Database Connection Error

```bash
# Check database is running
docker ps | grep sqlserver

# Or restart services
docker-compose down
docker-compose up --build
```

### API Not Responding

```bash
# Check API logs
docker-compose logs api

# Verify health check
curl http://localhost:5000/healthz
```

### Frontend Shows Blank Page

```bash
# Clear browser cache and reload
# Or open developer console (F12) to see errors

# Check API connectivity
curl -H "Authorization: Bearer dummy" http://localhost:5000/api/tasks
```

---

## 📚 Next Steps

- **Read** [API Documentation](./API_DOCUMENTATION.md) for detailed API reference
- **Learn** [Deployment Guide](./DEPLOYMENT_GUIDE.md) for production setup
- **Check** [README](./README.md) for architecture overview
- **Explore** `.github/workflows/` for CI/CD configuration

---

## 💡 Tips

- **Database Reset**: `docker-compose down -v && docker-compose up`
- **View Swagger UI**: http://localhost:5000/swagger (local dev only)
- **Development Mode**: Swagger UI and detailed errors shown
- **Production Mode**: Set `ASPNETCORE_ENVIRONMENT=Production`

---

## 🆘 Need Help?

1. Check service status: `docker-compose ps`
2. View error logs: `docker-compose logs <service>`
3. Verify all ports are available: `lsof -i :3000 :5000 :1433`
4. Ensure Docker daemon is running

---

**You're all set! Start with Docker Compose and gradually explore advanced features.** 🎉
