using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TaskManagementApi.Dtos;
using TaskManagementApi.Services;

namespace TaskManagementApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TasksController : ControllerBase
    {
        private readonly ITaskService _taskService;

        public TasksController(ITaskService taskService)
        {
            _taskService = taskService;
        }
        public async Task<IActionResult> CreateTask( CreateTaskDTO dto)
        {
            // For simplicity, we are using a hardcoded user ID. In a real application, you would get this from the authenticated user context.
            int userId = 1; 
            var task = await _taskService.CreateTaskAsync(dto, userId);
            return Ok(task);
        }
    }
}
