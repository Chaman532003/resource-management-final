using ResourceManagement.Data_Access_Layer.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;
using EntityTask = ResourceManagement.Data_Access_Layer.Models.Task;

namespace ResourceManagement.Data_Access_Layer.Interfaces
{
    public interface ITaskRepository
    {
        Task<IEnumerable<EntityTask>> GetAllTasksAsync();
        Task<EntityTask?> GetTaskByIdAsync(TaskIdDto idDto);
        Task<IEnumerable<EntityTask>> GetTasksByEmployeeAsync(EmployeeTaskRequestDto requestDto);
        Task AddTaskAsync(TaskDto taskDto);
        Task UpdateTaskAsync(TaskDto taskDto);
        Task DeleteTaskAsync(TaskIdDto idDto);
    }
}
