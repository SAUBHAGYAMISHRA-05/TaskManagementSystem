using TaskApi.Models;

namespace TaskApi.Services;

public interface ITaskService
{
    Task<IEnumerable<TaskItem>> GetAllTasksAsync();
    Task<TaskItem?> GetTaskByIdAsync(int id);
    Task<TaskItem> CreateTaskAsync(TaskItem task);
    Task UpdateTaskAsync(int id, TaskItem task);
    Task DeleteTaskAsync(int id);
}
