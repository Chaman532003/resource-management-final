using AutoMapper;
using Microsoft.EntityFrameworkCore;
using ResourceManagement.Data_Access_Layer.DTOs;
using ResourceManagement.Data_Access_Layer.Interfaces;
using ResourceManagement.Data_Access_Layer.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using EntityTask = ResourceManagement.Data_Access_Layer.Models.Task;
using Task = System.Threading.Tasks.Task;

namespace ResourceManagement.Data_Access_Layer.Repositories
{
    public class TaskRepository : ITaskRepository
    {
        private readonly ResourceManagementDbContext _context;

        public TaskRepository(ResourceManagementDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<EntityTask>> GetAllTasksAsync()
        {
            return await _context.Tasks
                .Include(t => t.Project)
                .Include(t => t.AssignedToNavigation)
                .Include(t => t.AssignedByNavigation)
                .ToListAsync();
        }

        public async Task<EntityTask?> GetTaskByIdAsync(string id)
        {
            return await _context.Tasks
                .Include(t => t.Project)
                .Include(t => t.AssignedToNavigation)
                .Include(t => t.AssignedByNavigation)
                .FirstOrDefaultAsync(t => t.TaskId == id);
        }

        public async Task<IEnumerable<EntityTask>> GetTasksByEmployeeAsync(Employee request)
        {
            return await _context.Tasks
                .Where(t => t.AssignedTo == request.EmpId)
                .Include(t => t.Project)
                .Include(t => t.AssignedToNavigation)
                .Include(t => t.AssignedByNavigation)
                .ToListAsync();
        }


        public async Task AddTaskAsync(EntityTask task)
        {
            await _context.Tasks.AddAsync(task);
            await _context.SaveChangesAsync();
        }

        public async Task<EntityTask> UpdateTaskAsync(EntityTask task)
        {
            var existingTask = await _context.Tasks
                .FirstOrDefaultAsync(t => t.TaskId == task.TaskId);

            if (existingTask != null)
            {
                
                await _context.SaveChangesAsync();
            }
            return existingTask;
        }

        public async Task DeleteTaskAsync(string id)
        {
            var taskEntity = await _context.Tasks
                .FirstOrDefaultAsync(t => t.TaskId == id);

            if (taskEntity != null)
            {
                _context.Tasks.Remove(taskEntity);
                await _context.SaveChangesAsync();
            }
        }
    }
}
