using Moq;
using ResourceManagement.Business_logic_layer.Services;
using ResourceManagement.Data_Access_Layer.Interfaces;
using ResourceManagement.Data_Access_Layer.Models;
using Task = System.Threading.Tasks.Task;


namespace ResourceManagement.Tests
{
    public class ProjectServiceTests
    {
        private readonly Mock<IProjectRepository> _mockRepository;
        private readonly ProjectService _service;

        public ProjectServiceTests()
        {
            _mockRepository = new Mock<IProjectRepository>();
            _service = new ProjectService(_mockRepository.Object);
        }

        [Fact]
        public async Task GetAllAsync_ReturnsAllProjects()
        {
            // Arrange
            var projects = new List<Project>
            {
                new Project { ProjId = "PROJ001", Name = "Project 1", Status = "Active" },
                new Project { ProjId = "PROJ002", Name = "Project 2", Status = "Completed" }
            };
            _mockRepository.Setup(r => r.GetAllAsync()).ReturnsAsync(projects);

            // Act
            var result = await _service.GetAllAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count());
            Assert.Contains(result, p => p.ProjId == "PROJ001");
            Assert.Contains(result, p => p.ProjId == "PROJ002");
        }

        [Fact]
        public async Task GetAllAsync_NoProjects_ReturnsEmptyList()
        {
            // Arrange
            var projects = new List<Project>();
            _mockRepository.Setup(r => r.GetAllAsync()).ReturnsAsync(projects);

            // Act
            var result = await _service.GetAllAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Empty(result);
        }

        [Fact]
        public async Task GetByIdAsync_ValidId_ReturnsProject()
        {
            // Arrange
            var projId = "PROJ001";
            var project = new Project
            {
                ProjId = projId,
                Name = "Test Project",
                Status = "Active",
                Description = "Test Description"
            };
            _mockRepository.Setup(r => r.GetByIdAsync(projId)).ReturnsAsync(project);

            // Act
            var result = await _service.GetByIdAsync(projId);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(projId, result.ProjId);
            Assert.Equal("Test Project", result.Name);
        }

        [Fact]
        public async Task GetByIdAsync_InvalidId_ReturnsNull()
        {
            // Arrange
            var projId = "INVALID";
            _mockRepository.Setup(r => r.GetByIdAsync(projId)).ReturnsAsync((Project?)null);

            // Act
            var result = await _service.GetByIdAsync(projId);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task AddAsync_ValidProject_CallsRepositoryAndSave()
        {
            // Arrange
            var project = new Project
            {
                ProjId = "PROJ001",
                Name = "New Project",
                Status = "Active"
            };
            _mockRepository.Setup(r => r.AddAsync(project)).Returns(System.Threading.Tasks.Task.CompletedTask);
            _mockRepository.Setup(r => r.SaveAsync()).Returns(System.Threading.Tasks.Task.CompletedTask);

            // Act
            await _service.AddAsync(project);

            // Assert
            _mockRepository.Verify(r => r.AddAsync(project), Times.Once);
            _mockRepository.Verify(r => r.SaveAsync(), Times.Once);
        }

        [Fact]
        public async Task AddAsync_ProjectWithAllProperties_CallsRepositoryAndSave()
        {
            // Arrange
            var project = new Project
            {
                ProjId = "PROJ003",
                Name = "Complete Project",
                DeptId = "DEPT001",
                ManagerId = "EMP001",
                Description = "Full project details",
                StartDate = new DateOnly(2024, 1, 1),
                EndDate = new DateOnly(2024, 12, 31),
                Status = "In Progress"
            };
            _mockRepository.Setup(r => r.AddAsync(project)).Returns(System.Threading.Tasks.Task.CompletedTask);
            _mockRepository.Setup(r => r.SaveAsync()).Returns(System.Threading.Tasks.Task.CompletedTask);

            // Act
            await _service.AddAsync(project);

            // Assert
            _mockRepository.Verify(r => r.AddAsync(project), Times.Once);
            _mockRepository.Verify(r => r.SaveAsync(), Times.Once);
        }

        [Fact]
        public async Task UpdateAsync_ValidProject_CallsRepositoryAndSave()
        {
            // Arrange
            var project = new Project
            {
                ProjId = "PROJ001",
                Name = "Updated Project",
                Status = "Completed"
            };
            _mockRepository.Setup(r => r.UpdateAsync(project)).Returns(System.Threading.Tasks.Task.CompletedTask);
            _mockRepository.Setup(r => r.SaveAsync()).Returns(System.Threading.Tasks.Task.CompletedTask);

            // Act
            await _service.UpdateAsync(project);

            // Assert
            _mockRepository.Verify(r => r.UpdateAsync(project), Times.Once);
            _mockRepository.Verify(r => r.SaveAsync(), Times.Once);
        }

        [Fact]
        public async Task UpdateAsync_ProjectWithUpdatedStatus_CallsRepositoryAndSave()
        {
            // Arrange
            var project = new Project
            {
                ProjId = "PROJ001",
                Name = "Updated Project",
                Status = "On Hold",
                Description = "Status changed to on hold"
            };
            _mockRepository.Setup(r => r.UpdateAsync(project)).Returns(System.Threading.Tasks.Task.CompletedTask);
            _mockRepository.Setup(r => r.SaveAsync()).Returns(System.Threading.Tasks.Task.CompletedTask);

            // Act
            await _service.UpdateAsync(project);

            // Assert
            _mockRepository.Verify(r => r.UpdateAsync(project), Times.Once);
            _mockRepository.Verify(r => r.SaveAsync(), Times.Once);
        }

        [Fact]
        public async Task DeleteAsync_ValidId_CallsRepositoryAndSave()
        {
            // Arrange
            var projId = "PROJ001";
            _mockRepository.Setup(r => r.DeleteAsync(projId)).Returns(System.Threading.Tasks.Task.CompletedTask);
            _mockRepository.Setup(r => r.SaveAsync()).Returns(System.Threading.Tasks.Task.CompletedTask);

            // Act
            await _service.DeleteAsync(projId);

            // Assert
            _mockRepository.Verify(r => r.DeleteAsync(projId), Times.Once);
            _mockRepository.Verify(r => r.SaveAsync(), Times.Once);
        }

        [Fact]
        public async Task DeleteAsync_EmptyId_StillCallsRepository()
        {
            // Arrange
            var projId = "";
            _mockRepository.Setup(r => r.DeleteAsync(projId)).Returns(System.Threading.Tasks.Task.CompletedTask);
            _mockRepository.Setup(r => r.SaveAsync()).Returns(System.Threading.Tasks.Task.CompletedTask);

            // Act
            await _service.DeleteAsync(projId);

            // Assert
            _mockRepository.Verify(r => r.DeleteAsync(projId), Times.Once);
            _mockRepository.Verify(r => r.SaveAsync(), Times.Once);
        }

        [Fact]
        public async Task DeleteAsync_MultipleDeletes_CallsSaveEachTime()
        {
            // Arrange
            var projId1 = "PROJ001";
            var projId2 = "PROJ002";
            _mockRepository.Setup(r => r.DeleteAsync(It.IsAny<string>())).Returns(System.Threading.Tasks.Task.CompletedTask);
            _mockRepository.Setup(r => r.SaveAsync()).Returns(System.Threading.Tasks.Task.CompletedTask);

            // Act
            await _service.DeleteAsync(projId1);
            await _service.DeleteAsync(projId2);

            // Assert
            _mockRepository.Verify(r => r.DeleteAsync(It.IsAny<string>()), Times.Exactly(2));
            _mockRepository.Verify(r => r.SaveAsync(), Times.Exactly(2));
        }
    }
}