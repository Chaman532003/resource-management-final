using Moq;
using ResourceManagement.Business_logic_layer.Interfaces;
using ResourceManagement.Business_logic_layer.Services;
using ResourceManagement.Data_Access_Layer.Interfaces;
using ResourceManagement.Data_Access_Layer.Models;
using System;
using System.Collections.Generic;
using Task=System.Threading.Tasks.Task;
using Xunit;

namespace ResourceManagement.Tests
{
    public class DepartmentServiceTests
    {
        private readonly Mock<IDepartmentRepository> _mockRepository;
        private readonly DepartmentService _service;

        public DepartmentServiceTests()
        {
            _mockRepository = new Mock<IDepartmentRepository>();
            _service = new DepartmentService(_mockRepository.Object);
        }

        [Fact]
        public async Task GetAllDepartments_ReturnsListOfDepartments()
        {
            // Arrange
            var departments = new List<Department>
            {
                new Department { DeptId = "D001", DeptName = "HR" },
                new Department { DeptId = "D002", DeptName = "Finance" }
            };

            _mockRepository.Setup(r => r.GetAllDepartments()).ReturnsAsync(departments);

            // Act
            var result = await _service.GetAllDepartments();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, ((List<Department>)result).Count);
        }

        [Fact]
        public async Task GetDepartmentById_ValidId_ReturnsDepartment()
        {
            // Arrange
            var deptId = "D001";
            var department = new Department { DeptId = deptId, DeptName = "IT" };

            _mockRepository.Setup(r => r.GetDepartmentById(deptId)).ReturnsAsync(department);

            // Act
            var result = await _service.GetDepartmentById(deptId);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(deptId, result.DeptId);
        }

        [Fact]
        public async Task GetDepartmentById_InvalidId_ReturnsNull()
        {
            // Arrange
            var deptId = "INVALID";
            _mockRepository.Setup(r => r.GetDepartmentById(deptId)).ReturnsAsync((Department?)null);

            // Act
            var result = await _service.GetDepartmentById(deptId);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task AddDepartment_ValidDepartment_ReturnsDepartment()
        {
            // Arrange
            var department = new Department { DeptId = "D003", DeptName = "Marketing" };
            _mockRepository.Setup(r => r.AddDepartment(department)).ReturnsAsync(department);

            // Act
            var result = await _service.AddDepartment(department);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Marketing", result.DeptName);
        }


        [Fact]
        public async Task UpdateDepartment_ValidInput_ReturnsUpdatedDepartment()
        {
            // Arrange
            var deptId = "D001";
            var updatedDept = new Department { DeptId = deptId, DeptName = "Updated HR" };
            _mockRepository.Setup(r => r.UpdateDepartment(deptId, updatedDept)).ReturnsAsync(updatedDept);

            // Act
            var result = await _service.UpdateDepartment(deptId, updatedDept);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Updated HR", result.DeptName);
        }

   

        [Fact]
        public async Task DeleteDepartment_ValidId_ReturnsTrue()
        {
            // Arrange
            var deptId = "D001";
            _mockRepository.Setup(r => r.DeleteDepartment(deptId)).ReturnsAsync(true);

            // Act
            var result = await _service.DeleteDepartment(deptId);

            // Assert
            Assert.True(result);
        }

        [Fact]
        public async Task DeleteDepartment_InvalidId_ReturnsFalse()
        {
            // Arrange
            var deptId = "INVALID";
            _mockRepository.Setup(r => r.DeleteDepartment(deptId)).ReturnsAsync(false);

            // Act
            var result = await _service.DeleteDepartment(deptId);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public async Task DeleteDepartment_EmptyId_ReturnsFalse()
        {
            // Arrange
            var deptId = string.Empty;

            // Act
            var result = await _service.DeleteDepartment(deptId);

            // Assert
            Assert.False(result);
        }
    }
}
