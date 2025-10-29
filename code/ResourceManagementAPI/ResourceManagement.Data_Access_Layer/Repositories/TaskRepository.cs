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
        private readonly IMapper _mapper;

        public TaskRepository(ResourceManagementDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<IEnumerable<EntityTask>> GetAllTasksAsync()
        {
            return await _context.Tasks
                .Include(t => t.Project)
                .Include(t => t.AssignedToNavigation)
                .Include(t => t.AssignedByNavigation)
                .ToListAsync();
        }

        public async Task<EntityTask?> GetTaskByIdAsync(TaskIdDto idDto)
        {
            return await _context.Tasks
                .Include(t => t.Project)
                .Include(t => t.AssignedToNavigation)
                .Include(t => t.AssignedByNavigation)
                .FirstOrDefaultAsync(t => t.TaskId == idDto.TaskId);
        }

        public async Task<IEnumerable<EntityTask>> GetTasksByEmployeeAsync(EmployeeTaskRequestDto requestDto)
        {
            return await _context.Tasks
                .Where(t => t.AssignedTo == requestDto.EmployeeId)
                .Include(t => t.Project)
                .Include(t => t.AssignedToNavigation)
                .Include(t => t.AssignedByNavigation)
                .ToListAsync();
        }


        public async Task AddTaskAsync(TaskDto taskDto)
        {
            var taskEntity = _mapper.Map<EntityTask>(taskDto);
            await _context.Tasks.AddAsync(taskEntity);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateTaskAsync(TaskDto taskDto)
        {
            var existingTask = await _context.Tasks
                .FirstOrDefaultAsync(t => t.TaskId == taskDto.TaskId);

            if (existingTask != null)
            {
                _mapper.Map(taskDto, existingTask);
                await _context.SaveChangesAsync();
            }
        }

        public async Task DeleteTaskAsync(TaskIdDto idDto)
        {
            var taskEntity = await _context.Tasks
                .FirstOrDefaultAsync(t => t.TaskId == idDto.TaskId);

            if (taskEntity != null)
            {
                _context.Tasks.Remove(taskEntity);
                await _context.SaveChangesAsync();
            }
        }
    }
}
