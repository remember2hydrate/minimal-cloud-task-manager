using Microsoft.EntityFrameworkCore;
using TaskManager.Api.Data;
using TaskManager.Core;

namespace TaskManager.Api.Services
{
    public class TaskService : ITaskService
    {
        private readonly TaskManagerContext _context;
        private readonly ILogger<TaskService> _logger;

        public TaskService(TaskManagerContext context, ILogger<TaskService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IEnumerable<TaskResponseDto>> GetAllTasksAsync()
        {
            _logger.LogInformation("Fetching all tasks");
            var tasks = await _context.Tasks.ToListAsync();
            return tasks.Select(MapToDto);
        }

        public async Task<TaskResponseDto> GetTaskByIdAsync(Guid id)
        {
            _logger.LogInformation("Fetching task {TaskId}", id);
            var task = await _context.Tasks.FirstOrDefaultAsync(t => t.Id == id);
            if (task == null)
                throw new KeyNotFoundException($"Task {id} not found");
            return MapToDto(task);
        }

        public async Task<TaskResponseDto> CreateTaskAsync(CreateTaskDto dto)
        {
            _logger.LogInformation("Creating new task: {Title}", dto.Title);
            var task = new Task
            {
                Title = dto.Title,
                Description = dto.Description
            };

            _context.Tasks.Add(task);
            await _context.SaveChangesAsync();
            _logger.LogInformation("Task created with ID {TaskId}", task.Id);
            return MapToDto(task);
        }

        public async Task<TaskResponseDto> UpdateTaskAsync(Guid id, UpdateTaskDto dto)
        {
            _logger.LogInformation("Updating task {TaskId}", id);
            var task = await _context.Tasks.FirstOrDefaultAsync(t => t.Id == id);
            if (task == null)
                throw new KeyNotFoundException($"Task {id} not found");

            if (!string.IsNullOrEmpty(dto.Title))
                task.Title = dto.Title;
            if (!string.IsNullOrEmpty(dto.Description))
                task.Description = dto.Description;
            if (dto.IsCompleted.HasValue)
                task.IsCompleted = dto.IsCompleted.Value;

            task.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            _logger.LogInformation("Task {TaskId} updated", id);
            return MapToDto(task);
        }

        public async Task<bool> DeleteTaskAsync(Guid id)
        {
            _logger.LogInformation("Deleting task {TaskId}", id);
            var task = await _context.Tasks.FirstOrDefaultAsync(t => t.Id == id);
            if (task == null)
                throw new KeyNotFoundException($"Task {id} not found");

            _context.Tasks.Remove(task);
            await _context.SaveChangesAsync();
            _logger.LogInformation("Task {TaskId} deleted", id);
            return true;
        }

        private static TaskResponseDto MapToDto(Task task)
        {
            return new TaskResponseDto
            {
                Id = task.Id,
                Title = task.Title,
                Description = task.Description,
                IsCompleted = task.IsCompleted,
                CreatedAt = task.CreatedAt,
                UpdatedAt = task.UpdatedAt
            };
        }
    }
}
