const API_BASE_URL = import.meta.env.VITE_API_URL || 'http://localhost:5000/api';
let token = localStorage.getItem('authToken');

export async function getToken() {
    if (!token) {
        const response = await fetch(`${API_BASE_URL}/auth/token`, {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify({ userId: 'user-' + Math.random().toString(36).substr(2, 9) })
        });
        const data = await response.json();
        token = data.token;
        localStorage.setItem('authToken', token);
    }
    return token;
}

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

    if (!response.ok) {
        const error = await response.json().catch(() => ({ error: 'Unknown error' }));
        throw new Error(error.error || `HTTP ${response.status}`);
    }

    if (response.status === 204) return null;
    return response.json();
}

export function getTasks() {
    return request('/tasks');
}

export function getTask(id) {
    return request(`/tasks/${id}`);
}

export function createTask(title, description) {
    return request('/tasks', {
        method: 'POST',
        body: JSON.stringify({ title, description })
    });
}

export function updateTask(id, updates) {
    return request(`/tasks/${id}`, {
        method: 'PUT',
        body: JSON.stringify(updates)
    });
}

export function deleteTask(id) {
    return request(`/tasks/${id}`, {
        method: 'DELETE'
    });
}
