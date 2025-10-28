using AutoMapper;
using ResourceManagement.Business_logic_layer.Interfaces;
using ResourceManagement.Data_Access_Layer.DTOs;
using ResourceManagement.Data_Access_Layer.Interfaces;
using ResourceManagement.Data_Access_Layer.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
using Task = System.Threading.Tasks.Task;

namespace ResourceManagement.Business_logic_layer.Services
{
    public class TaskService : ITaskService
    {
        private readonly ITaskRepository _repository;
        private readonly IMapper _mapper;

        public TaskService(ITaskRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<TaskDto>> GetAllTasksAsync()
        {
            var tasks = await _repository.GetAllTasksAsync();
            return _mapper.Map<IEnumerable<TaskDto>>(tasks);
        }

        public async Task<TaskDto?> GetTaskByIdAsync(TaskIdDto idDto)
        {
            var task = await _repository.GetTaskByIdAsync(idDto);
            return _mapper.Map<TaskDto?>(task);
        }

        public async Task<IEnumerable<TaskDto>> GetTasksByEmployeeAsync(EmployeeTaskRequestDto requestDto)
        {
            var tasks = await _repository.GetTasksByEmployeeAsync(requestDto);
            return _mapper.Map<IEnumerable<TaskDto>>(tasks);
        }


        public async Task AddTaskAsync(TaskDto taskDto)
        {
            await _repository.AddTaskAsync(taskDto);
        }

        public async Task UpdateTaskAsync(TaskDto taskDto)
        {
            await _repository.UpdateTaskAsync(taskDto);
        }

        public async Task DeleteTaskAsync(TaskIdDto idDto)
        {
            await _repository.DeleteTaskAsync(idDto);
        }
    }
}
