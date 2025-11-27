# API Documentation

## Base URL
```
http://localhost:5000/api
```

## Authentication

All requests (except `/auth/token`) require a Bearer token in the Authorization header:
```
Authorization: Bearer <token>
```

### Get Token

**Endpoint**: `POST /auth/token`

**Request**:
```json
{
  "userId": "user-123"
}
```

**Response** (200 OK):
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "expiresIn": 3600
}
```

**Note**: Token expires in 1 hour. Request a new one when needed.

---

## Tasks

### List All Tasks

**Endpoint**: `GET /tasks`

**Response** (200 OK):
```json
[
  {
    "id": "550e8400-e29b-41d4-a716-446655440000",
    "title": "Complete project",
    "description": "Finish the cloud task manager",
    "isCompleted": false,
    "createdAt": "2025-01-15T10:30:00Z",
    "updatedAt": "2025-01-15T10:30:00Z"
  }
]
```

---

### Get Task by ID

**Endpoint**: `GET /tasks/{id}`

**Parameters**:
- `id` (UUID) - Task ID

**Response** (200 OK):
```json
{
  "id": "550e8400-e29b-41d4-a716-446655440000",
  "title": "Complete project",
  "description": "Finish the cloud task manager",
  "isCompleted": false,
  "createdAt": "2025-01-15T10:30:00Z",
  "updatedAt": "2025-01-15T10:30:00Z"
}
```

**Response** (404 Not Found):
```json
{
  "error": "Task not found"
}
```

---

### Create Task

**Endpoint**: `POST /tasks`

**Request**:
```json
{
  "title": "Complete project",
  "description": "Finish the cloud task manager"
}
```

**Validation**:
- `title` (required): 1-255 characters
- `description` (optional): 0-2000 characters

**Response** (201 Created):
```json
{
  "id": "550e8400-e29b-41d4-a716-446655440000",
  "title": "Complete project",
  "description": "Finish the cloud task manager",
  "isCompleted": false,
  "createdAt": "2025-01-15T10:30:00Z",
  "updatedAt": "2025-01-15T10:30:00Z"
}
```

**Response** (400 Bad Request):
```json
{
  "title": ["Title is required"],
  "description": ["Description cannot exceed 2000 characters"]
}
```

---

### Update Task

**Endpoint**: `PUT /tasks/{id}`

**Parameters**:
- `id` (UUID) - Task ID

**Request** (all fields optional):
```json
{
  "title": "Updated title",
  "description": "Updated description",
  "isCompleted": true
}
```

**Response** (200 OK):
```json
{
  "id": "550e8400-e29b-41d4-a716-446655440000",
  "title": "Updated title",
  "description": "Updated description",
  "isCompleted": true,
  "createdAt": "2025-01-15T10:30:00Z",
  "updatedAt": "2025-01-15T11:45:00Z"
}
```

**Response** (404 Not Found):
```json
{
  "error": "Task not found"
}
```

---

### Delete Task

**Endpoint**: `DELETE /tasks/{id}`

**Parameters**:
- `id` (UUID) - Task ID

**Response** (204 No Content)

**Response** (404 Not Found):
```json
{
  "error": "Task not found"
}
```

---

## Health Check

**Endpoint**: `GET /healthz`

**Response** (200 OK):
```json
{
  "status": "healthy",
  "timestamp": "2025-01-15T10:30:00Z"
}
```

---

## Error Handling

### Common Error Responses

**401 Unauthorized** (missing or invalid token):
```json
{
  "error": "Unauthorized"
}
```

**500 Internal Server Error**:
```json
{
  "error": "Internal server error"
}
```

---

## Rate Limiting

Currently no rate limiting. To add:
1. Implement middleware in `Program.cs`
2. Configure thresholds per endpoint
3. Return 429 Too Many Requests

---

## Examples

### cURL

```bash
# Get token
curl -X POST http://localhost:5000/api/auth/token \
  -H "Content-Type: application/json" \
  -d '{"userId": "user-123"}'

# Store token
TOKEN="eyJhbGciOiJIUzI1NiIs..."

# List tasks
curl http://localhost:5000/api/tasks \
  -H "Authorization: Bearer $TOKEN"

# Create task
curl -X POST http://localhost:5000/api/tasks \
  -H "Authorization: Bearer $TOKEN" \
  -H "Content-Type: application/json" \
  -d '{"title": "My Task", "description": "Task description"}'
```

### JavaScript

```javascript
const token = await getToken(); // From frontend/src/api/tasks.js
const tasks = await fetch('http://localhost:5000/api/tasks', {
  headers: { 'Authorization': `Bearer ${token}` }
}).then(r => r.json());
```

---

## Swagger/OpenAPI

Access interactive API documentation at:
```
http://localhost:5000/swagger
```

(Available in Development mode only)
