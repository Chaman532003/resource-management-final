using Microsoft.AspNetCore.Mvc;
using ResourceManagement.Business_logic_layer.Interfaces;
using ResourceManagement.Data_Access_Layer.DTOs;
using System.Threading.Tasks;

namespace ResourceManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TaskController : ControllerBase
    {
        private readonly ITaskService _taskService;

        public TaskController(ITaskService taskService)
        {
            _taskService = taskService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllTasks()
        {
            var tasks = await _taskService.GetAllTasksAsync();
            return Ok(tasks);
        }

        [HttpPost("GetById")]
        public async Task<IActionResult> GetTaskById([FromBody] TaskIdDto idDto)
        {
            var task = await _taskService.GetTaskByIdAsync(idDto);
            if (task == null)
                return NotFound($"Task with ID {idDto.TaskId} not found.");

            return Ok(task);
        }
        [HttpPost("Employee")]
        public async Task<IActionResult> GetTasksByEmployee([FromBody] EmployeeTaskRequestDto requestDto)
        {
            var tasks = await _taskService.GetTasksByEmployeeAsync(requestDto);
            return Ok(tasks);
        }


        [HttpPost]
        public async Task<IActionResult> AddTask([FromBody] TaskDto dto)
        {
            await _taskService.AddTaskAsync(dto);
            return Ok("Task added successfully.");
        }

        [HttpPut]
        public async Task<IActionResult> UpdateTask([FromBody] TaskDto dto)
        {
            await _taskService.UpdateTaskAsync(dto);
            return Ok("Task updated successfully.");
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteTask([FromBody] TaskIdDto idDto)
        {
            await _taskService.DeleteTaskAsync(idDto);
            return Ok("Task deleted successfully.");
        }
    }
}
