using System;
using System.Collections.Generic;
using Task =  System.Threading.Tasks.Task;
using Moq;
using ResourceManagement.Business_logic_layer.Services;
using ResourceManagement.Data_Access_Layer.DTOs;
using ResourceManagement.Data_Access_Layer.Interfaces;
using ResourceManagement.Data_Access_Layer.Models;
using Xunit;

namespace ResourceManagement.Tests
{
    public class AlertsServiceTests
    {
        private readonly Mock<IAlertsRepository> _mockRepository;
        private readonly AlertsService _service;

        public AlertsServiceTests()
        {
            _mockRepository = new Mock<IAlertsRepository>();
            _service = new AlertsService(_mockRepository.Object);
        }

        [Fact]
        public async Task GetAllAlertsAsync_ReturnsListOfAlerts()
        {
            // Arrange
            var alerts = new List<Alert>
            {
                new Alert { AlertId = "A1", EmployeeId = "EMP001", AlertType = "Info", Message = "Test Alert 1" },
                new Alert { AlertId = "A2", EmployeeId = "EMP002", AlertType = "Warning", Message = "Test Alert 2" }
            };

            _mockRepository.Setup(r => r.GetAllAlertsAsync()).ReturnsAsync(alerts);

            // Act
            var result = await _service.GetAllAlertsAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, ((List<Alert>)result).Count);
        }

        [Fact]
        public async Task GetAlertByAlertIdAsync_ValidRequest_ReturnsAlert()
        {
            // Arrange
            var request = new AlertRequest { AlertId = "A1" };
            var alert = new Alert { AlertId = "A1", EmployeeId = "EMP001", AlertType = "Info", Message = "Test Alert 1" };

            _mockRepository.Setup(r => r.GetAlertByAlertIdAsync(request.AlertId)).ReturnsAsync(alert);

            // Act
            var result = await _service.GetAlertByAlertIdAsync(request);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("A1", result!.AlertId);
            Assert.Equal("EMP001", result.EmployeeId);
        }

        [Fact]
        public async Task GetAlertByAlertIdAsync_InvalidRequest_ReturnsNull()
        {
            // Arrange
            var request = new AlertRequest { AlertId = "INVALID" };
            _mockRepository.Setup(r => r.GetAlertByAlertIdAsync(request.AlertId)).ReturnsAsync((Alert?)null);

            // Act
            var result = await _service.GetAlertByAlertIdAsync(request);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task AddAlertAsync_ValidAlert_ReturnsTrue()
        {
            // Arrange
            var alert = new AlertsDto
            {
                AlertId = "A3",
                EmployeeId = "EMP003",
                AlertType = "Critical",
                Message = "Test Alert 3"
            };

            _mockRepository.Setup(r => r.AddAlertAsync(It.IsAny<Alert>())).ReturnsAsync(true);

            // Act
            var result = await _service.AddAlertAsync(alert);

            // Assert
            Assert.True(result);
            Assert.NotEqual(default, alert.CreatedAt); // CreatedAt should be set
        }

        [Fact]
        public async Task DeleteAlertByAlertIdAsync_ValidRequest_ReturnsTrue()
        {
            // Arrange
            var request = new AlertRequest { AlertId = "A1" };
            _mockRepository.Setup(r => r.DeleteAlertByAlertIdAsync(request.AlertId)).ReturnsAsync(true);

            // Act
            var result = await _service.DeleteAlertByAlertIdAsync(request);

            // Assert
            Assert.True(result);
        }

        [Fact]
        public async Task DeleteAlertByAlertIdAsync_InvalidRequest_ReturnsFalse()
        {
            // Arrange
            var request = new AlertRequest { AlertId = "INVALID" };
            _mockRepository.Setup(r => r.DeleteAlertByAlertIdAsync(request.AlertId)).ReturnsAsync(false);

            // Act
            var result = await _service.DeleteAlertByAlertIdAsync(request);

            // Assert
            Assert.False(result);
        }
    }
}
