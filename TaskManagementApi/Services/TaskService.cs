using TaskManagementApi.Dtos;
using TaskManagementApi.Models;
using TaskManagementApi.Repositories;

namespace TaskManagementApi.Services
{
    public class TaskService : ITaskService
    {
        private readonly ITaskRepository _taskRepository;

        public TaskService( ITaskRepository taskRepository)
        {
            _taskRepository = taskRepository;
        }
        public async Task<TaskItem> CreateTaskAsync(CreateTaskDTO dto, int userId)
        {
            var task = new TaskItem
            {
                Title = dto.Title,
                ProjectId = dto.ProjectId,
                AssignedUserId = userId,
                CreatedAt = DateTime.UtcNow
            };

            await _taskRepository.AddAsync(task);
            await _taskRepository.SaveChangesAsync();

            return task;
        }
    }
}
