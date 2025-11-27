DEPLOYMENT_GUIDE.md
# Deployment Guide

## Production Deployment Checklist

### Security
- [ ] Change JWT secret in `k8s/app.yaml`
- [ ] Change database password
- [ ] Enable HTTPS/TLS ingress
- [ ] Configure firewall rules
- [ ] Set up SSL certificates (cert-manager)
- [ ] Review CORS origins
- [ ] Enable pod security policies

### Configuration
- [ ] Update container image registry
- [ ] Set resource limits appropriately
- [ ] Configure persistent storage
- [ ] Set up log aggregation (ELK/Splunk)
- [ ] Enable monitoring (Prometheus/Grafana)
- [ ] Set up alerting

### Database
- [ ] Configure backups
- [ ] Enable encryption at rest
- [ ] Set up replication
- [ ] Test recovery procedures
- [ ] Configure retention policies

### Kubernetes
- [ ] Use managed Kubernetes (EKS/GKE/AKS)
- [ ] Enable RBAC
- [ ] Set up network policies
- [ ] Configure ingress controller
- [ ] Enable pod autoscaling
- [ ] Set up cluster autoscaling

## Deployment Steps

### 1. Prepare Registry

```bash
# For Docker Hub
docker login

# For GitHub Container Registry
docker login ghcr.io

# For Amazon ECR
aws ecr create-repository --repository-name task-manager-api
aws ecr create-repository --repository-name task-manager-frontend
```

### 2. Build and Push Images

```bash
# Backend
docker build -t your-registry/task-manager-api:v1.0.0 ./backend
docker push your-registry/task-manager-api:v1.0.0

# Frontend
docker build -t your-registry/task-manager-frontend:v1.0.0 ./frontend
docker push your-registry/task-manager-frontend:v1.0.0
```

### 3. Update Manifests

Edit `k8s/app.yaml`:
```yaml
image: your-registry/task-manager-api:v1.0.0
image: your-registry/task-manager-frontend:v1.0.0
```

### 4. Deploy to Kubernetes

```bash
# Create namespace and deploy
kubectl apply -f k8s/app.yaml
kubectl apply -f k8s/security.yaml

# Verify
kubectl get all -n task-manager
```

### 5. Configure Ingress

```yaml
apiVersion: networking.k8s.io/v1
kind: Ingress
metadata:
  name: task-manager-ingress
  namespace: task-manager
spec:
  ingressClassName: nginx
  tls:
  - hosts:
    - api.example.com
    secretName: api-tls
  - hosts:
    - app.example.com
    secretName: app-tls
  rules:
  - host: api.example.com
    http:
      paths:
      - path: /
        pathType: Prefix
        backend:
          service:
            name: api
            port:
              number: 5000
  - host: app.example.com
    http:
      paths:
      - path: /
        pathType: Prefix
        backend:
          service:
            name: frontend
            port:
              number: 3000
```

## Scaling

### Horizontal Scaling
HPAs auto-scale pods based on CPU. Adjust thresholds in `k8s/app.yaml`.

### Vertical Scaling
Increase resource requests/limits:
```yaml
resources:
  requests:
    memory: "512Mi"
    cpu: "250m"
  limits:
    memory: "1Gi"
    cpu: "1000m"
```

### Database Scaling
- Read replicas for SQL Server
- Connection pooling optimization
- Query indexing

## Monitoring

### Prometheus Metrics
Add ServiceMonitor:
```yaml
apiVersion: monitoring.coreos.com/v1
kind: ServiceMonitor
metadata:
  name: task-manager-api
  namespace: task-manager
spec:
  selector:
    matchLabels:
      app: api
  endpoints:
  - port: metrics
```

### Logs
```bash
# View pod logs
kubectl logs -n task-manager deployment/api -f

# Log aggregation example with Fluentd
# Configure in your log stack
```

## Troubleshooting

### API not responding
```bash
# Check pod status
kubectl describe pod -n task-manager <pod-name>

# Check logs
kubectl logs -n task-manager <pod-name>

# Port forward
kubectl port-forward -n task-manager pod/<pod-name> 5000:5000
```

### Database connectivity issues
```bash
# Check database pod
kubectl exec -it -n task-manager sqlserver-0 -- bash

# Test SQL connection
sqlcmd -S localhost -U sa -P $SA_PASSWORD
```

### Frontend not loading
```bash
# Check service
kubectl get svc -n task-manager frontend

# Check pod logs
kubectl logs -n task-manager deployment/frontend
```

## Backup & Recovery

### Database Backup
```bash
# Backup database
kubectl exec -n task-manager sqlserver-0 -- \
  /opt/mssql-tools/bin/sqlcmd -S localhost -U sa \
  -Q "BACKUP DATABASE TaskManagerDb TO DISK = '/var/opt/mssql/backup/db.bak'"
```

### PVC Backup
```bash
# Backup persistent volume
kubectl get pvc -n task-manager
kubectl snapshot create sqlserver-backup -n task-manager sqlserver-storage
```

## Disaster Recovery

1. **Restore Database**: Restore backup to new database
2. **Restore Volumes**: Use snapshot to recreate volume
3. **Redeploy Manifests**: Apply all YAML files
4. **Verify**: Run health checks and tests

## Cost Optimization

- Use spot instances for non-critical workloads
- Right-size resource requests
- Implement resource quotas
- Use namespaces for multi-tenancy
- Enable cluster autoscaling
