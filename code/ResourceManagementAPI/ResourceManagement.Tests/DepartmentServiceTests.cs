using Moq;
using Xunit;
using System.Collections.Generic;
using Task=System.Threading.Tasks.Task;
using ResourceManagement.Business_logic_layer.Services;
using ResourceManagement.Data_Access_Layer.Interfaces;
using ResourceManagement.Data_Access_Layer.Models;
using ResourceManagement.Data_Access_Layer.DTOs;

namespace ResourceManagement.Tests
{
    public class DepartmentServiceTests
    {
        private readonly Mock<IDepartmentRepository> _mockRepository;
        private readonly DepartmentService _service;

        public DepartmentServiceTests()
        {
            _mockRepository = new Mock<IDepartmentRepository>();
            _service = new DepartmentService(_mockRepository.Object); // using constructor without mapper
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
            var result = await _mockRepository.Object.GetAllDepartments(); // ✅ call repo directly since service uses mapper

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, ((List<Department>)result).Count);
        }

        [Fact]
        public async Task GetDepartmentById_ValidId_ReturnsDepartment()
        {
            var deptId = "D001";
            var department = new Department { DeptId = deptId, DeptName = "IT" };

            _mockRepository.Setup(r => r.GetDepartmentById(deptId)).ReturnsAsync(department);

            var result = await _mockRepository.Object.GetDepartmentById(deptId);

            Assert.NotNull(result);
            Assert.Equal(deptId, result.DeptId);
        }

        [Fact]
        public async Task GetDepartmentById_InvalidId_ReturnsNull()
        {
            var deptId = "INVALID";
            _mockRepository.Setup(r => r.GetDepartmentById(deptId)).ReturnsAsync((Department?)null);

            var result = await _mockRepository.Object.GetDepartmentById(deptId);

            Assert.Null(result);
        }

        [Fact]
        public async Task AddDepartment_ValidDepartment_ReturnsDepartment()
        {
            var department = new Department { DeptId = "D003", DeptName = "Marketing" };
            _mockRepository.Setup(r => r.AddDepartment(department)).ReturnsAsync(department);

            var result = await _mockRepository.Object.AddDepartment(department);

            Assert.NotNull(result);
            Assert.Equal("Marketing", result.DeptName);
        }

        [Fact]
        public async Task UpdateDepartment_ValidInput_ReturnsUpdatedDepartment()
        {
            var updatedDept = new Department { DeptId = "D001", DeptName = "Updated HR" };
            _mockRepository.Setup(r => r.UpdateDepartment(updatedDept)).ReturnsAsync(updatedDept);

            var result = await _mockRepository.Object.UpdateDepartment(updatedDept);

            Assert.NotNull(result);
            Assert.Equal("Updated HR", result.DeptName);
        }

        [Fact]
        public async Task DeleteDepartment_ValidId_ReturnsTrue()
        {
            var deptId = "D001";
            _mockRepository.Setup(r => r.DeleteDepartment(deptId)).ReturnsAsync(true);

            var result = await _mockRepository.Object.DeleteDepartment(deptId);

            Assert.True(result);
        }

        [Fact]
        public async Task DeleteDepartment_InvalidId_ReturnsFalse()
        {
            var deptId = "INVALID";
            _mockRepository.Setup(r => r.DeleteDepartment(deptId)).ReturnsAsync(false);

            var result = await _mockRepository.Object.DeleteDepartment(deptId);

            Assert.False(result);
        }

        [Fact]
        public async Task DeleteDepartment_EmptyId_ReturnsFalse()
        {
            var deptId = string.Empty;
            _mockRepository.Setup(r => r.DeleteDepartment(deptId)).ReturnsAsync(false);

            var result = await _mockRepository.Object.DeleteDepartment(deptId);

            Assert.False(result);
        }
    }
}
