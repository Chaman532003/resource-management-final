using AutoMapper;
using ResourceManagement.Business_logic_layer.Interfaces;
using ResourceManagement.Data_Access_Layer.DTOs;
using ResourceManagement.Data_Access_Layer.Interfaces;
using ResourceManagement.Data_Access_Layer.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
using Task = System.Threading.Tasks.Task;
using EntityTask=ResourceManagement.Data_Access_Layer.Models.Task;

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

        public TaskService(ITaskRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<TaskDto>> GetAllTasksAsync()
        {
            var tasks = await _repository.GetAllTasksAsync();
            return _mapper.Map<IEnumerable<TaskDto>>(tasks);
        }

        public async Task<TaskDto?> GetTaskByIdAsync(TaskIdDto idDto)
        {
            var task = await _repository.GetTaskByIdAsync(idDto.TaskId);
            return _mapper.Map<TaskDto?>(task);
        }

        public async Task<IEnumerable<TaskDto>> GetTasksByEmployeeAsync(EmployeeTaskRequestDto requestDto)
        {
            var request = _mapper.Map<Employee>(requestDto);
            var tasks = await _repository.GetTasksByEmployeeAsync(request);
            return _mapper.Map<IEnumerable<TaskDto>>(tasks);
        }


        public async Task AddTaskAsync(TaskDto taskDto)
        {
            var task = _mapper.Map<EntityTask>(taskDto);
            await _repository.AddTaskAsync(task);
        }

        public async Task UpdateTaskAsync(TaskDto taskDto)
        {
            var task = _mapper.Map<EntityTask>(taskDto);
            await _repository.UpdateTaskAsync(task);
        }

        public async Task DeleteTaskAsync(TaskIdDto idDto)
        {
            await _repository.DeleteTaskAsync(idDto.TaskId);
        }
    }
}
