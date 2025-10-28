using AutoMapper;
using Moq;
using ResourceManagement.Business_logic_layer.Services;
using ResourceManagement.Data_Access_Layer.DTOs;
using ResourceManagement.Data_Access_Layer.Interfaces;
using ResourceManagement.Data_Access_Layer.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;
using Task = System.Threading.Tasks.Task;

namespace ResourceManagement.Tests
{
    public class ProjectServiceTests
    {
        private readonly Mock<IProjectRepository> _mockRepository;
        private readonly Mock<IMapper> _mockMapper;
        private readonly ProjectService _service;

        public ProjectServiceTests()
        {
            _mockRepository = new Mock<IProjectRepository>();
            _mockMapper = new Mock<IMapper>();
            _service = new ProjectService(_mockRepository.Object, _mockMapper.Object);
        }

        [Fact]
        public async Task GetAllProjectsAsync_ShouldReturnMappedProjects()
        {
            // Arrange
            var projects = new List<Project>
            {
                new Project { ProjId = "P1", Name = "Test Project 1" },
                new Project { ProjId = "P2", Name = "Test Project 2" }
            };

            var mappedProjects = new List<ProjectDto>
            {
                new ProjectDto { ProjId = "P1", Name = "Test Project 1" },
                new ProjectDto { ProjId = "P2", Name = "Test Project 2" }
            };

            _mockRepository.Setup(r => r.GetAllProjectsAsync()).ReturnsAsync(projects);
            _mockMapper.Setup(m => m.Map<IEnumerable<ProjectDto>>(projects)).Returns(mappedProjects);

            // Act
            var result = await _service.GetAllProjectsAsync();

            // Assert
            Assert.Equal(2, result.Count());
            Assert.Equal("P1", result.First().ProjId);
        }

        [Fact]
        public async Task GetProjectByIdAsync_ShouldReturnMappedProject_WhenExists()
        {
            // Arrange
            var idDto = new ProjectIdDto { ProjId = "P1" };
            var project = new Project { ProjId = "P1", Name = "Test Project" };
            var mappedProject = new ProjectDto { ProjId = "P1", Name = "Test Project" };

            _mockRepository.Setup(r => r.GetProjectByIdAsync(idDto)).ReturnsAsync(project);
            _mockMapper.Setup(m => m.Map<ProjectDto?>(project)).Returns(mappedProject);

            // Act
            var result = await _service.GetProjectByIdAsync(idDto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("P1", result!.ProjId);
        }

        [Fact]
        public async Task AddProjectAsync_ShouldCallRepository()
        {
            // Arrange
            var projectDto = new ProjectDto { ProjId = "P1", Name = "New Project" };

            // Act
            await _service.AddProjectAsync(projectDto);

            // Assert
            _mockRepository.Verify(r => r.AddProjectAsync(projectDto), Times.Once);
        }

        [Fact]
        public async Task UpdateProjectAsync_ShouldCallRepository()
        {
            // Arrange
            var projectDto = new ProjectDto { ProjId = "P1", Name = "Updated Project" };

            // Act
            await _service.UpdateProjectAsync(projectDto);

            // Assert
            _mockRepository.Verify(r => r.UpdateProjectAsync(projectDto), Times.Once);
        }

        [Fact]
        public async Task DeleteProjectAsync_ShouldCallRepository()
        {
            // Arrange
            var idDto = new ProjectIdDto { ProjId = "P1" };

            // Act
            await _service.DeleteProjectAsync(idDto);

            // Assert
            _mockRepository.Verify(r => r.DeleteProjectAsync(idDto), Times.Once);
        }
    }
}
