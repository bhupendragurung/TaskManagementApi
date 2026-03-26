using TaskManagementApi.Models;

namespace TaskManagementApi.Repositories
{
    public interface ITaskRepository
    {
        Task<TaskItem> GetByIdAsync(int id);
        Task AddAsync(TaskItem task);
        Task SaveChangesAsync();


    }
}
