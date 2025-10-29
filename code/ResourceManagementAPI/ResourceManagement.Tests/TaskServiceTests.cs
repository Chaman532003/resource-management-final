using AutoMapper;
using Moq;
using ResourceManagement.Business_logic_layer.Services;
using ResourceManagement.Data_Access_Layer.DTOs;
using ResourceManagement.Data_Access_Layer.Interfaces;
using ResourceManagement.Data_Access_Layer.Models;
using Xunit;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Task = System.Threading.Tasks.Task;

namespace ResourceManagement.Tests
{
    public class TaskServiceTests
    {
        private readonly Mock<ITaskRepository> _mockRepository;
        private readonly Mock<IMapper> _mockMapper;
        private readonly TaskService _service;

        public TaskServiceTests()
        {
            _mockRepository = new Mock<ITaskRepository>();
            _mockMapper = new Mock<IMapper>();
            _service = new TaskService(_mockRepository.Object, _mockMapper.Object);
        }

        [Fact]
        public async Task GetAllTasksAsync_ShouldReturnMappedTasks()
        {
            // Arrange
            var tasks = new List<ResourceManagement.Data_Access_Layer.Models.Task>
            {
                new ResourceManagement.Data_Access_Layer.Models.Task { TaskId = "T1", Title = "Task 1" },
                new ResourceManagement.Data_Access_Layer.Models.Task { TaskId = "T2", Title = "Task 2" }
            };

            var mappedTasks = new List<TaskDto>
            {
                new TaskDto { TaskId = "T1", Title = "Task 1" },
                new TaskDto { TaskId = "T2", Title = "Task 2" }
            };

            _mockRepository.Setup(r => r.GetAllTasksAsync()).ReturnsAsync(tasks);
            _mockMapper.Setup(m => m.Map<IEnumerable<TaskDto>>(tasks)).Returns(mappedTasks);

            // Act
            var result = await _service.GetAllTasksAsync();

            // Assert
            Assert.Equal(2, result.Count());
            Assert.Equal("T1", result.First().TaskId);
        }

        [Fact]
        public async Task GetTaskByIdAsync_ShouldReturnMappedTask_WhenExists()
        {
            // Arrange
            var idDto = new TaskIdDto { TaskId = "T1" };
            var task = new ResourceManagement.Data_Access_Layer.Models.Task { TaskId = "T1", Title = "Sample Task" };
            var mappedTask = new TaskDto { TaskId = "T1", Title = "Sample Task" };

            _mockRepository.Setup(r => r.GetTaskByIdAsync(idDto)).ReturnsAsync(task);
            _mockMapper.Setup(m => m.Map<TaskDto?>(task)).Returns(mappedTask);

            // Act
            var result = await _service.GetTaskByIdAsync(idDto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("T1", result!.TaskId);
        }

        [Fact]
        public async Task GetTasksByEmployeeAsync_ShouldReturnMappedTasks()
        {
            // Arrange
            var requestDto = new EmployeeTaskRequestDto { EmployeeId = "E1" };

            var tasks = new List<ResourceManagement.Data_Access_Layer.Models.Task>
            {
                new ResourceManagement.Data_Access_Layer.Models.Task { TaskId = "T1", Title = "Employee Task 1" }
            };

            var mappedTasks = new List<TaskDto>
            {
                new TaskDto { TaskId = "T1", Title = "Employee Task 1" }
            };

            _mockRepository.Setup(r => r.GetTasksByEmployeeAsync(requestDto)).ReturnsAsync(tasks);
            _mockMapper.Setup(m => m.Map<IEnumerable<TaskDto>>(tasks)).Returns(mappedTasks);

            // Act
            var result = await _service.GetTasksByEmployeeAsync(requestDto);

            // Assert
            Assert.Single(result);
            Assert.Equal("T1", result.First().TaskId);
        }

        [Fact]
        public async Task AddTaskAsync_ShouldCallRepository()
        {
            // Arrange
            var taskDto = new TaskDto { TaskId = "T1", Title = "New Task" };

            // Act
            await _service.AddTaskAsync(taskDto);

            // Assert
            _mockRepository.Verify(r => r.AddTaskAsync(taskDto), Times.Once);
        }

        [Fact]
        public async Task UpdateTaskAsync_ShouldCallRepository()
        {
            // Arrange
            var taskDto = new TaskDto { TaskId = "T1", Title = "Updated Task" };

            // Act
            await _service.UpdateTaskAsync(taskDto);

            // Assert
            _mockRepository.Verify(r => r.UpdateTaskAsync(taskDto), Times.Once);
        }

        [Fact]
        public async Task DeleteTaskAsync_ShouldCallRepository()
        {
            // Arrange
            var idDto = new TaskIdDto { TaskId = "T1" };

            // Act
            await _service.DeleteTaskAsync(idDto);

            // Assert
            _mockRepository.Verify(r => r.DeleteTaskAsync(idDto), Times.Once);
        }
    }
}
