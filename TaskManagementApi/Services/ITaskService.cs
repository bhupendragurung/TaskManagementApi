using TaskManagementApi.Dtos;
using TaskManagementApi.Models;

namespace TaskManagementApi.Services
{
    public interface ITaskService
    {
        Task<TaskItem> CreateTaskAsync(CreateTaskDTO dto, int userId);
    }
}
