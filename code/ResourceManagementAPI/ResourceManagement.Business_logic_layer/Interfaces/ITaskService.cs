using ResourceManagement.Data_Access_Layer.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ResourceManagement.Business_logic_layer.Interfaces
{
    public interface ITaskService
    {
        Task<IEnumerable<TaskDto>> GetAllTasksAsync();
        Task<TaskDto?> GetTaskByIdAsync(TaskIdDto idDto);
        Task<IEnumerable<TaskDto>> GetTasksByEmployeeAsync(EmployeeTaskRequestDto requestDto);
        Task AddTaskAsync(TaskDto taskDto);
        Task UpdateTaskAsync(TaskDto taskDto);
        Task DeleteTaskAsync(TaskIdDto idDto);
    }
}
