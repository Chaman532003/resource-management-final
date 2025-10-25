using AutoMapper;
using Moq;
using ResourceManagement.Business_logic_layer.Services;
using ResourceManagement.Data_Access_Layer.DTOs;
using ResourceManagement.Data_Access_Layer.Interfaces;
using ResourceManagement.Data_Access_Layer.Models;
using ResourceManagement.Data_Access_Layer.Repositories;
using System.Threading.Tasks;
using Task = System.Threading.Tasks.Task;

namespace ResourceManagement.Tests
{
    public class EmployeeDetailsServiceTests
    {
        private readonly Mock<IEmployeeDetailsRepository> _mockRepository;
        private readonly EmployeeDetailsService _service;

        public EmployeeDetailsServiceTests()
        {
            _mockRepository = new Mock<IEmployeeDetailsRepository>();
            _service = new EmployeeDetailsService(_mockRepository.Object);
        }

        [Fact]
        public async Task GetMyProfileAsync_ValidEmpId_ReturnsEmployee()
        {
            // Arrange
            var empId = "EMP001";
            var employee = new Employee { EmpId = empId, Name = "Test Employee" };
            _mockRepository.Setup(r => r.GetMyProfileAsync(empId)).ReturnsAsync(employee);

            // Act
            var result = await _service.GetMyProfileAsync(empId);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(empId, result.EmpId);
        }

        [Fact]
        public async Task GetMyProfileAsync_InvalidEmpId_ReturnsNull()
        {
            // Arrange
            var empId = "INVALID";
            _mockRepository.Setup(r => r.GetMyProfileAsync(empId)).ReturnsAsync((Employee?)null);

            // Act
            var result = await _service.GetMyProfileAsync(empId);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task UploadMyProfilePhotoAsync_NullPhotoData_ReturnsFalse()
        {
            // Arrange
            var empId = "EMP001";
            byte[]? photoData = null;

            // Act
            var result = await _service.UploadMyProfilePhotoAsync(empId, photoData!);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public async Task UploadMyProfilePhotoAsync_EmptyPhotoData_ReturnsFalse()
        {
            // Arrange
            var empId = "EMP001";
            var photoData = Array.Empty<byte>();

            // Act
            var result = await _service.UploadMyProfilePhotoAsync(empId, photoData);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public async Task UploadMyProfilePhotoAsync_ValidPhotoData_ReturnsTrue()
        {
            // Arrange
            var empId = "EMP001";
            var photoData = new byte[] { 1, 2, 3, 4 };
            _mockRepository.Setup(r => r.UploadMyProfilePhotoAsync(empId, photoData)).ReturnsAsync(true);

            // Act
            var result = await _service.UploadMyProfilePhotoAsync(empId, photoData);

            // Assert
            Assert.True(result);
        }

        [Fact]
        public async Task CreateEmployeeAsync_ValidDto_ReturnsEmpId()
        {
            // Arrange
            var dto = new EmployeeProfileDto { Name = "New Employee", Email = "test@test.com" };
            var expectedEmpId = "EMP20241201120000";
            _mockRepository.Setup(r => r.CreateEmployeeAsync(dto)).ReturnsAsync(expectedEmpId);

            // Act
            var result = await _service.CreateEmployeeAsync(dto);

            // Assert
            Assert.Equal(expectedEmpId, result);
        }

        [Fact]
        public async Task CreateEmployeeAsync_NullDto_ThrowsArgumentNullException()
        {
            // Arrange
            EmployeeProfileDto? dto = null;

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentNullException>(() => _service.CreateEmployeeAsync(dto!));
        }

        [Fact]
        public async Task DeleteEmployeeAsync_ValidEmpId_ReturnsTrue()
        {
            // Arrange
            var empId = "EMP001";
            _mockRepository.Setup(r => r.DeleteEmployeeAsync(empId)).ReturnsAsync(true);

            // Act
            var result = await _service.DeleteEmployeeAsync(empId);

            // Assert
            Assert.True(result);
        }

        [Fact]
        public async Task DeleteEmployeeAsync_EmptyEmpId_ReturnsFalse()
        {
            // Arrange
            var empId = "";

            // Act
            var result = await _service.DeleteEmployeeAsync(empId);

            // Assert
            Assert.False(result);
        }
    }
}