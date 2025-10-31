using Microsoft.EntityFrameworkCore;
using ResourceManagement.Data_Access_Layer.Models;
using ResourceManagement.Data_Access_Layer.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using Task=System.Threading.Tasks.Task;
using Xunit;

namespace ResourceManagement.Tests.Repositories
{
    public class TaskRepositoryTests
    {
        private readonly ResourceManagementDbContext _context;
        private readonly TaskRepository _repository;

        public TaskRepositoryTests()
        {
            var options = new DbContextOptionsBuilder<ResourceManagementDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new ResourceManagementDbContext(options);
            _repository = new TaskRepository(_context);
        }

        [Fact]
        public async Task AddTaskAsync_ShouldAddTask()
        {
            // Arrange
            var task = new ResourceManagement.Data_Access_Layer.Models.Task
            {
                TaskId = "T1",
                Title = "Test Task",
                AssignedTo = "E1",
                AssignedBy = "E2"
            };

            // Act
            await _repository.AddTaskAsync(task);
            var result = await _context.Tasks.FirstOrDefaultAsync(t => t.TaskId == "T1");

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Test Task", result.Title);
        }

        [Fact]
        public async Task GetAllTasksAsync_ShouldReturnAllTasks()
        {
            // Arrange
            _context.Tasks.AddRange(
                new ResourceManagement.Data_Access_Layer.Models.Task { TaskId = "T1", Title = "Task 1" },
                new ResourceManagement.Data_Access_Layer.Models.Task { TaskId = "T2", Title = "Task 2" }
            );
            await _context.SaveChangesAsync();

            // Act
            var result = await _repository.GetAllTasksAsync();

            // Assert
            Assert.Equal(2, result.Count());
        }

        [Fact]
        public async Task GetTaskByIdAsync_ShouldReturnTask_WhenExists()
        {
            // Arrange
            var task = new ResourceManagement.Data_Access_Layer.Models.Task
            {
                TaskId = "T1",
                Title = "Existing Task"
            };
            _context.Tasks.Add(task);
            await _context.SaveChangesAsync();

            // Act
            var result = await _repository.GetTaskByIdAsync("T1");

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Existing Task", result.Title);
        }

        [Fact]
        public async Task GetTasksByEmployeeAsync_ShouldReturnTasksForEmployee()
        {
            // Arrange
            var employee = new Employee { EmpId = "E1", Name = "John" };

            _context.Tasks.AddRange(
                new ResourceManagement.Data_Access_Layer.Models.Task { TaskId = "T1", Title = "Task 1", AssignedTo = "E1" },
                new ResourceManagement.Data_Access_Layer.Models.Task { TaskId = "T2", Title = "Task 2", AssignedTo = "E2" }
            );
            await _context.SaveChangesAsync();

            // Act
            var result = await _repository.GetTasksByEmployeeAsync(employee);

            // Assert
            Assert.Single(result);
            Assert.Equal("E1", result.First().AssignedTo);
        }

        [Fact]
        public async Task UpdateTaskAsync_ShouldUpdateExistingTask()
        {
            // Arrange
            var task = new ResourceManagement.Data_Access_Layer.Models.Task
            {
                TaskId = "T1",
                Title = "Old Title"
            };
            _context.Tasks.Add(task);
            await _context.SaveChangesAsync();

            // Act
            task.Title = "Updated Title";
            var result = await _repository.UpdateTaskAsync(task);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Updated Title", result.Title);
        }

        [Fact]
        public async Task DeleteTaskAsync_ShouldRemoveTask()
        {
            // Arrange
            var task = new ResourceManagement.Data_Access_Layer.Models.Task
            {
                TaskId = "T1",
                Title = "To Delete"
            };
            _context.Tasks.Add(task);
            await _context.SaveChangesAsync();

            // Act
            await _repository.DeleteTaskAsync("T1");
            var result = await _context.Tasks.FirstOrDefaultAsync(t => t.TaskId == "T1");

            // Assert
            Assert.Null(result);
        }
    }
}
