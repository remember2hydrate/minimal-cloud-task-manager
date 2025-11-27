<template>
  <div class="task-list">
    <h2>My Tasks</h2>
    <div v-if="loading" class="loading">Loading...</div>
    <div v-else-if="error" class="error">{{ error }}</div>
    <div v-else>
      <div class="task-form">
        <input
          v-model="newTitle"
          type="text"
          placeholder="Task title"
          @keyup.enter="addTask"
          class="input"
        />
        <textarea
          v-model="newDescription"
          placeholder="Description (optional)"
          class="input textarea"
        ></textarea>
        <button @click="addTask" class="btn btn-primary">Add Task</button>
      </div>

      <div v-if="tasks.length === 0" class="empty">No tasks yet. Create one!</div>
      <ul v-else class="tasks">
        <li v-for="task in tasks" :key="task.id" class="task-item" :class="{ completed: task.isCompleted }">
          <div class="task-content">
            <input
              type="checkbox"
              :checked="task.isCompleted"
              @change="toggleTask(task.id, !task.isCompleted)"
              class="checkbox"
            />
            <div class="task-text">
              <h3>{{ task.title }}</h3>
              <p v-if="task.description">{{ task.description }}</p>
              <small>{{ formatDate(task.updatedAt) }}</small>
            </div>
          </div>
          <button @click="removeTask(task.id)" class="btn btn-delete">Delete</button>
        </li>
      </ul>
    </div>
  </div>
</template>

<script>
import { ref, onMounted } from 'vue';
import { getTasks, createTask, updateTask, deleteTask } from '../api/tasks';

export default {
  name: 'TaskList',
  setup() {
    const tasks = ref([]);
    const loading = ref(false);
    const error = ref(null);
    const newTitle = ref('');
    const newDescription = ref('');

    const loadTasks = async () => {
      loading.value = true;
      error.value = null;
      try {
        tasks.value = await getTasks();
      } catch (err) {
        error.value = `Failed to load tasks: ${err.message}`;
      } finally {
        loading.value = false;
      }
    };

    const addTask = async () => {
      if (!newTitle.value.trim()) {
        error.value = 'Task title is required';
        return;
      }

      try {
        const task = await createTask(newTitle.value, newDescription.value);
        tasks.value.push(task);
        newTitle.value = '';
        newDescription.value = '';
        error.value = null;
      } catch (err) {
        error.value = `Failed to add task: ${err.message}`;
      }
    };

    const toggleTask = async (id, isCompleted) => {
      try {
        const updated = await updateTask(id, { isCompleted });
        const index = tasks.value.findIndex(t => t.id === id);
        if (index !== -1) tasks.value[index] = updated;
        error.value = null;
      } catch (err) {
        error.value = `Failed to update task: ${err.message}`;
      }
    };

    const removeTask = async (id) => {
      if (!confirm('Delete this task?')) return;
      try {
        await deleteTask(id);
        tasks.value = tasks.value.filter(t => t.id !== id);
        error.value = null;
      } catch (err) {
        error.value = `Failed to delete task: ${err.message}`;
      }
    };

    const formatDate = (dateString) => {
      return new Date(dateString).toLocaleDateString();
    };

    onMounted(loadTasks);

    return {
      tasks,
      loading,
      error,
      newTitle,
      newDescription,
      addTask,
      toggleTask,
      removeTask,
      formatDate
    };
  }
};
</script>

<style scoped>
.task-list {
  max-width: 600px;
  margin: 2rem auto;
  padding: 2rem;
}

h2 {
  color: #333;
  margin-bottom: 1.5rem;
}

.task-form {
  display: flex;
  flex-direction: column;
  gap: 1rem;
  margin-bottom: 2rem;
  padding: 1rem;
  background: #f5f5f5;
  border-radius: 8px;
}

.input {
  padding: 0.75rem;
  border: 1px solid #ddd;
  border-radius: 4px;
  font-size: 1rem;
  font-family: inherit;
}

.textarea {
  resize: vertical;
  min-height: 80px;
}

.btn {
  padding: 0.75rem 1.5rem;
  border: none;
  border-radius: 4px;
  cursor: pointer;
  font-size: 1rem;
  font-weight: 500;
  transition: all 0.2s;
}

.btn-primary {
  background: #007bff;
  color: white;
}

.btn-primary:hover {
  background: #0056b3;
}

.btn-delete {
  background: #dc3545;
  color: white;
  padding: 0.5rem 1rem;
  font-size: 0.9rem;
}

.btn-delete:hover {
  background: #c82333;
}

.tasks {
  list-style: none;
  padding: 0;
}

.task-item {
  display: flex;
  align-items: center;
  justify-content: space-between;
  padding: 1rem;
  margin-bottom: 0.5rem;
  background: white;
  border: 1px solid #ddd;
  border-radius: 4px;
  transition: all 0.2s;
}

.task-item:hover {
  box-shadow: 0 2px 8px rgba(0, 0, 0, 0.1);
}

.task-item.completed {
  opacity: 0.6;
  background: #f9f9f9;
}

.task-content {
  display: flex;
  align-items: flex-start;
  gap: 1rem;
  flex: 1;
}

.checkbox {
  margin-top: 0.25rem;
  cursor: pointer;
}

.task-text h3 {
  margin: 0 0 0.25rem 0;
  color: #333;
}

.task-text.completed h3 {
  text-decoration: line-through;
}

.task-text p {
  margin: 0.25rem 0;
  color: #666;
  font-size: 0.9rem;
}

.task-text small {
  color: #999;
}

.empty {
  text-align: center;
  color: #999;
  padding: 2rem;
}

.loading,
.error {
  padding: 1rem;
  text-align: center;
  border-radius: 4px;
}

.loading {
  background: #e3f2fd;
  color: #1976d2;
}

.error {
  background: #ffebee;
  color: #c62828;
}
</style>
