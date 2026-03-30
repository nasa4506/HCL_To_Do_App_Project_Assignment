using TaskManagement.Api.DTOs;
using TaskManagement.Api.Models;
using TaskManagement.Api.Repositories;

namespace TaskManagement.Api.Services
{
    public class TaskService : ITaskService
    {
        private readonly ITaskRepository _repository;

        public TaskService(ITaskRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<TaskItemDto>> GetAllTasksAsync()
        {
            var tasks = await _repository.GetAllAsync();
            return tasks.Select(MapToDto);
        }

        public async Task<TaskItemDto?> GetTaskByIdAsync(int id)
        {
            var task = await _repository.GetByIdAsync(id);
            return task == null ? null : MapToDto(task);
        }

        public async Task<TaskItemDto> CreateTaskAsync(CreateTaskDto createDto)
        {
            var task = new TaskItem
            {
                Title = createDto.Title,
                Description = createDto.Description,
                IsCompleted = false,
                Priority = (TaskPriority)createDto.Priority,
                DueDate = createDto.DueDate,
                Category = createDto.Category,
                CreatedAt = DateTime.UtcNow
            };

            var createdTask = await _repository.AddAsync(task);
            return MapToDto(createdTask);
        }

        public async Task<TaskItemDto?> UpdateTaskAsync(int id, UpdateTaskDto updateDto)
        {
            var task = await _repository.GetByIdAsync(id);
            if (task == null) return null;

            task.Title = updateDto.Title;
            task.Description = updateDto.Description;
            task.IsCompleted = updateDto.IsCompleted;
            task.Priority = (TaskPriority)updateDto.Priority;
            task.DueDate = updateDto.DueDate;
            task.Category = updateDto.Category;
            task.UpdatedAt = DateTime.UtcNow;

            await _repository.UpdateAsync(task);
            return MapToDto(task);
        }

        public async Task<bool> DeleteTaskAsync(int id)
        {
            var exists = await _repository.ExistsAsync(id);
            if (!exists) return false;

            await _repository.DeleteAsync(id);
            return true;
        }

        public async Task<TaskItemDto?> ToggleTaskAsync(int id)
        {
            var task = await _repository.GetByIdAsync(id);
            if (task == null) return null;

            task.IsCompleted = !task.IsCompleted;
            task.UpdatedAt = DateTime.UtcNow;

            await _repository.UpdateAsync(task);
            return MapToDto(task);
        }

        public async Task<IEnumerable<TaskItemDto>> GetCompletedTasksAsync()
        {
            var tasks = await _repository.GetCompletedAsync();
            return tasks.Select(MapToDto);
        }

        public async Task<IEnumerable<TaskItemDto>> GetPendingTasksAsync()
        {
            var tasks = await _repository.GetPendingAsync();
            return tasks.Select(MapToDto);
        }

        public async Task<IEnumerable<TaskItemDto>> SearchTasksAsync(string query)
        {
            var tasks = await _repository.SearchAsync(query);
            return tasks.Select(MapToDto);
        }

        public async Task<IEnumerable<TaskItemDto>> GetTasksByPriorityAsync(int priority)
        {
            var tasks = await _repository.GetByPriorityAsync((TaskPriority)priority);
            return tasks.Select(MapToDto);
        }

        public async Task<IEnumerable<TaskItemDto>> GetTasksByCategoryAsync(string category)
        {
            var tasks = await _repository.GetByCategoryAsync(category);
            return tasks.Select(MapToDto);
        }

        public async Task<TaskStatsDto> GetTaskStatsAsync()
        {
            var (total, completed, pending) = await _repository.GetTaskStatsAsync();
            return new TaskStatsDto
            {
                Total = total,
                Completed = completed,
                Pending = pending
            };
        }

        private static TaskItemDto MapToDto(TaskItem task)
        {
            return new TaskItemDto
            {
                Id = task.Id,
                Title = task.Title,
                Description = task.Description,
                IsCompleted = task.IsCompleted,
                Priority = (int)task.Priority,
                DueDate = task.DueDate,
                Category = task.Category,
                CreatedAt = task.CreatedAt,
                UpdatedAt = task.UpdatedAt
            };
        }
    }
}
