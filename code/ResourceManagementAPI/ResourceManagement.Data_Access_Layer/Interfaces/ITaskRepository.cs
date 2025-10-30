using ResourceManagement.Data_Access_Layer.DTOs;
using ResourceManagement.Data_Access_Layer.Models;
using System.Collections.Generic;
using Task=System.Threading.Tasks.Task;
using EntityTask = ResourceManagement.Data_Access_Layer.Models.Task;

namespace ResourceManagement.Data_Access_Layer.Interfaces
{
    public interface ITaskRepository
    {
        Task<IEnumerable<EntityTask>> GetAllTasksAsync();
        Task<EntityTask?> GetTaskByIdAsync(string id);
        Task<IEnumerable<EntityTask>> GetTasksByEmployeeAsync(Employee request);
        Task AddTaskAsync(EntityTask task);
        Task<EntityTask> UpdateTaskAsync(EntityTask task);
        Task DeleteTaskAsync(string id);
    }
}
