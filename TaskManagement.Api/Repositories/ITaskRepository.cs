using TaskManagement.Api.Models;

namespace TaskManagement.Api.Repositories
{
    public interface ITaskRepository
    {
        Task<IEnumerable<TaskItem>> GetAllAsync();
        Task<TaskItem?> GetByIdAsync(int id);
        Task<TaskItem> AddAsync(TaskItem task);
        Task UpdateAsync(TaskItem task);
        Task DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
        Task<IEnumerable<TaskItem>> GetCompletedAsync();
        Task<IEnumerable<TaskItem>> GetPendingAsync();
        Task<IEnumerable<TaskItem>> SearchAsync(string query);
        Task<IEnumerable<TaskItem>> GetByPriorityAsync(TaskPriority priority);
        Task<IEnumerable<TaskItem>> GetByCategoryAsync(string category);
        Task<(int Total, int Completed, int Pending)> GetTaskStatsAsync();
    }
}
