using Microsoft.EntityFrameworkCore;
using Moq;
using ResourceManagement.Data_Access_Layer.DTOs;
using ResourceManagement.Data_Access_Layer.Models;
using ResourceManagement.Data_Access_Layer.Repositories;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Task=System.Threading.Tasks.Task;
using Xunit;

namespace ResourceManagement.Tests
{
    public class ProjectAssignmentRepositoryTests
    {
        private readonly Mock<DbSet<ProjectAssignment>> _mockSet;
        private readonly Mock<ResourceManagementDbContext> _mockContext;
        private readonly ProjectAssignmentRepository _repository;

        public ProjectAssignmentRepositoryTests()
        {
            _mockSet = new Mock<DbSet<ProjectAssignment>>();
            _mockContext = new Mock<ResourceManagementDbContext>(new DbContextOptions<ResourceManagementDbContext>());
            _mockContext.Setup(c => c.ProjectAssignments).Returns(_mockSet.Object);

            _repository = new ProjectAssignmentRepository(_mockContext.Object);
        }

        [Fact]
        public async Task GetAllAssignmentsAsync_ReturnsAssignmentsList()
        {
            // Arrange
            var data = new List<ProjectAssignment>
            {
                new ProjectAssignment { AssignmentId = "A1", ProjectId = "P1", EmployeeId = "E1", Status = "Active" },
                new ProjectAssignment { AssignmentId = "A2", ProjectId = "P2", EmployeeId = "E2", Status = "Completed" }
            }.AsQueryable();

            _mockSet.As<IQueryable<ProjectAssignment>>().Setup(m => m.Provider).Returns(data.Provider);
            _mockSet.As<IQueryable<ProjectAssignment>>().Setup(m => m.Expression).Returns(data.Expression);
            _mockSet.As<IQueryable<ProjectAssignment>>().Setup(m => m.ElementType).Returns(data.ElementType);
            _mockSet.As<IQueryable<ProjectAssignment>>().Setup(m => m.GetEnumerator()).Returns(data.GetEnumerator());

            // Act
            var result = await _repository.GetAllAssignmentsAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count());
        }

        [Fact]
        public async Task GetAssignmentByAssignmentIdAsync_ValidId_ReturnsAssignment()
        {
            // Arrange
            var data = new ProjectAssignment { AssignmentId = "A1", ProjectId = "P1", EmployeeId = "E1", Status = "Active" };
            _mockSet.Setup(m => m.FindAsync("A1")).ReturnsAsync(data);

            var request = new ProjectAssignmentRequest { AssignmentId = "A1" };

            // Act
            var result = await _repository.GetAssignmentByAssignmentIdAsync(request);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("P1", result.ProjectId);
        }

        [Fact]
        public async Task GetAssignmentByAssignmentIdAsync_InvalidId_ReturnsNull()
        {
            // Arrange
            _mockSet.Setup(m => m.FindAsync("INVALID")).ReturnsAsync((ProjectAssignment?)null);

            var request = new ProjectAssignmentRequest { AssignmentId = "INVALID" };

            // Act
            var result = await _repository.GetAssignmentByAssignmentIdAsync(request);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task AddProjectAssignmentAsync_ValidInput_ReturnsTrue()
        {
            // Arrange
            var assignment = new ProjectAssignment { AssignmentId = "A3", ProjectId = "P3", EmployeeId = "E3", Status = "Pending" };

            _mockSet.Setup(m => m.AddAsync(assignment, It.IsAny<CancellationToken>()))
                    .ReturnsAsync((Microsoft.EntityFrameworkCore.ChangeTracking.EntityEntry<ProjectAssignment>)null!);
            _mockContext.Setup(m => m.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);

            // Act
            var result = await _repository.AddProjectAssignmentAsync(assignment);

            // Assert
            Assert.True(result);
            _mockSet.Verify(m => m.AddAsync(It.Is<ProjectAssignment>(a => a.AssignmentId == "A3"), It.IsAny<CancellationToken>()), Times.Once);
            _mockContext.Verify(m => m.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task UpdateAssignmentByAssignmentIdAsync_ValidInput_ReturnsTrue()
        {
            // Arrange
            var assignment = new ProjectAssignment { AssignmentId = "A1", ProjectId = "P1", EmployeeId = "E1", Status = "Updated" };
            _mockSet.Setup(m => m.Update(It.IsAny<ProjectAssignment>()));
            _mockContext.Setup(m => m.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);

            // Act
            var result = await _repository.UpdateAssignmentByAssignmentIdAsync(assignment);

            // Assert
            Assert.True(result);
            _mockSet.Verify(m => m.Update(It.Is<ProjectAssignment>(a => a.AssignmentId == "A1")), Times.Once);
            _mockContext.Verify(m => m.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task DeleteAssignmentByAssignmentIdAsync_ValidId_ReturnsTrue()
        {
            // Arrange
            var assignment = new ProjectAssignment { AssignmentId = "A1" };
            var request = new ProjectAssignmentRequest { AssignmentId = "A1" };

            _mockSet.Setup(m => m.FindAsync("A1")).ReturnsAsync(assignment);
            _mockSet.Setup(m => m.Remove(assignment));
            _mockContext.Setup(m => m.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);

            // Act
            var result = await _repository.DeleteAssignmentByAssignmentIdAsync(request);

            // Assert
            Assert.True(result);
            _mockSet.Verify(m => m.Remove(It.Is<ProjectAssignment>(a => a.AssignmentId == "A1")), Times.Once);
        }

        [Fact]
        public async Task DeleteAssignmentByAssignmentIdAsync_InvalidId_ReturnsFalse()
        {
            // Arrange
            var request = new ProjectAssignmentRequest { AssignmentId = "INVALID" };
            _mockSet.Setup(m => m.FindAsync("INVALID")).ReturnsAsync((ProjectAssignment?)null);

            // Act
            var result = await _repository.DeleteAssignmentByAssignmentIdAsync(request);

            // Assert
            Assert.False(result);
            _mockSet.Verify(m => m.Remove(It.IsAny<ProjectAssignment>()), Times.Never);
        }
    }
}
