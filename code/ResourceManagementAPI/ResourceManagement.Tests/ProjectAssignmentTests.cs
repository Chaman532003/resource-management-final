using Moq;
using ResourceManagement.Business_logic_layer.Services;
using ResourceManagement.Data_Access_Layer.DTOs;
using ResourceManagement.Data_Access_Layer.Interfaces;
using ResourceManagement.Data_Access_Layer.Models;
using System.Collections.Generic;
using Task = System.Threading.Tasks.Task;
using Xunit;

namespace ResourceManagement.Tests
{
    public class ProjectAssignmentServiceTests
    {
        private readonly Mock<IProjectAssignmentRepository> _mockRepository;
        private readonly ProjectAssignmentService _service;

        public ProjectAssignmentServiceTests()
        {
            _mockRepository = new Mock<IProjectAssignmentRepository>();
            _service = new ProjectAssignmentService(_mockRepository.Object);
        }

        [Fact]
        public async Task GetAllAssignmentsAsync_ReturnsListOfAssignments()
        {
            // Arrange
            var assignments = new List<ProjectAssignment>
            {
                new ProjectAssignment { AssignmentId = "A1", ProjectId = "P1", EmployeeId = "E1", Status = "Active" },
                new ProjectAssignment { AssignmentId = "A2", ProjectId = "P2", EmployeeId = "E2", Status = "Completed" }
            };

            _mockRepository.Setup(r => r.GetAllAssignmentsAsync()).ReturnsAsync(assignments);

            // Act
            var result = await _service.GetAllAssignmentsAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, ((List<ProjectAssignment>)result).Count);
        }

        [Fact]
        public async Task GetAssignmentByAssignmentIdAsync_ValidRequest_ReturnsAssignment()
        {
            // Arrange
            var request = new ProjectAssignmentRequest { AssignmentId = "A1" };
            var assignment = new ProjectAssignment
            {
                AssignmentId = "A1",
                ProjectId = "P1",
                EmployeeId = "E1",
                Status = "Active"
            };

            _mockRepository.Setup(r => r.GetAssignmentByAssignmentIdAsync(request)).ReturnsAsync(assignment);

            // Act
            var result = await _service.GetAssignmentByAssignmentIdAsync(request);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("A1", result!.AssignmentId);
            Assert.Equal("P1", result.ProjectId);
        }

        [Fact]
        public async Task GetAssignmentByAssignmentIdAsync_InvalidRequest_ReturnsNull()
        {
            // Arrange
            var request = new ProjectAssignmentRequest { AssignmentId = "INVALID" };
            _mockRepository.Setup(r => r.GetAssignmentByAssignmentIdAsync(request)).ReturnsAsync((ProjectAssignment?)null);

            // Act
            var result = await _service.GetAssignmentByAssignmentIdAsync(request);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task AddAssignmentAsync_ValidAssignment_ReturnsTrue()
        {
            // Arrange
            var assignment = new ProjectAssignment
            {
                AssignmentId = "A3",
                ProjectId = "P3",
                EmployeeId = "E3",
                Status = "Pending"
            };

            _mockRepository.Setup(r => r.AddProjectAssignmentAsync(It.IsAny<ProjectAssignment>())).ReturnsAsync(true);

            // Act
            var result = await _service.AddProjectAssignmentAsync(assignment);

            // Assert
            Assert.True(result);
            _mockRepository.Verify(r => r.AddProjectAssignmentAsync(It.Is<ProjectAssignment>(a => a.AssignmentId == "A3")), Times.Once);
        }

        [Fact]
        public async Task UpdateAssignmentByAssignmentIdAsync_ValidAssignment_ReturnsTrue()
        {
            // Arrange
            var assignment = new ProjectAssignment
            {
                AssignmentId = "A1",
                ProjectId = "P1",
                EmployeeId = "E1",
                Status = "Updated"
            };

            _mockRepository.Setup(r => r.UpdateAssignmentByAssignmentIdAsync(assignment)).ReturnsAsync(true);

            // Act
            var result = await _service.UpdateAssignmentByAssignmentIdAsync(assignment);

            // Assert
            Assert.True(result);
            _mockRepository.Verify(r => r.UpdateAssignmentByAssignmentIdAsync(assignment), Times.Once);
        }

        [Fact]
        public async Task UpdateAssignmentByAssignmentIdAsync_InvalidAssignment_ReturnsFalse()
        {
            // Arrange
            var assignment = new ProjectAssignment { AssignmentId = "INVALID" };
            _mockRepository.Setup(r => r.UpdateAssignmentByAssignmentIdAsync(assignment)).ReturnsAsync(false);

            // Act
            var result = await _service.UpdateAssignmentByAssignmentIdAsync(assignment);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public async Task DeleteAssignmentByAssignmentIdAsync_ValidRequest_ReturnsTrue()
        {
            // Arrange
            var request = new ProjectAssignmentRequest { AssignmentId = "A1" };
            _mockRepository.Setup(r => r.DeleteAssignmentByAssignmentIdAsync(request)).ReturnsAsync(true);

            // Act
            var result = await _service.DeleteAssignmentByAssignmentIdAsync(request);

            // Assert
            Assert.True(result);
            _mockRepository.Verify(r => r.DeleteAssignmentByAssignmentIdAsync(request), Times.Once);
        }

        [Fact]
        public async Task DeleteAssignmentByAssignmentIdAsync_InvalidRequest_ReturnsFalse()
        {
            // Arrange
            var request = new ProjectAssignmentRequest { AssignmentId = "INVALID" };
            _mockRepository.Setup(r => r.DeleteAssignmentByAssignmentIdAsync(request)).ReturnsAsync(false);

            // Act
            var result = await _service.DeleteAssignmentByAssignmentIdAsync(request);

            // Assert
            Assert.False(result);
        }
    }
}
