using ResourceManagement.Data_Access_Layer.DTOs;
using ResourceManagement.Data_Access_Layer.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
using Task = System.Threading.Tasks.Task;

namespace ResourceManagement.Data_Access_Layer.Interfaces
{
    public interface ITaskRepository
    {
        Task<IEnumerable<Task>> GetAllTasksAsync();
        Task<Task?> GetTaskByIdAsync(TaskIdDto idDto);
        Task<IEnumerable<Task>> GetTasksByEmployeeAsync(string employeeId); // employee view
        Task AddTaskAsync(TaskDto taskDto);
        Task UpdateTaskAsync(TaskDto taskDto);
        Task DeleteTaskAsync(TaskIdDto idDto);
    }
}
