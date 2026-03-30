using TaskManagement.Api.DTOs;

namespace TaskManagement.Api.Services
{
    public interface ITaskService
    {
        Task<IEnumerable<TaskItemDto>> GetAllTasksAsync();
        Task<TaskItemDto?> GetTaskByIdAsync(int id);
        Task<TaskItemDto> CreateTaskAsync(CreateTaskDto createDto);
        Task<TaskItemDto?> UpdateTaskAsync(int id, UpdateTaskDto updateDto);
        Task<bool> DeleteTaskAsync(int id);
        Task<TaskItemDto?> ToggleTaskAsync(int id);
        Task<IEnumerable<TaskItemDto>> GetCompletedTasksAsync();
        Task<IEnumerable<TaskItemDto>> GetPendingTasksAsync();
        Task<IEnumerable<TaskItemDto>> SearchTasksAsync(string query);
        Task<IEnumerable<TaskItemDto>> GetTasksByPriorityAsync(int priority);
        Task<IEnumerable<TaskItemDto>> GetTasksByCategoryAsync(string category);
        Task<TaskStatsDto> GetTaskStatsAsync();
    }
}
