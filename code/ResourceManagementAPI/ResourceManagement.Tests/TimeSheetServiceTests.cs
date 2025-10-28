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
    public class TimeSheetServiceTests
    {
        private readonly Mock<ITimeSheetRepository> _mockRepository;
        private readonly TimeSheetService _service;

        public TimeSheetServiceTests()
        {
            _mockRepository = new Mock<ITimeSheetRepository>();
            _service = new TimeSheetService(_mockRepository.Object);
        }

        [Fact]
        public async Task GetAllTimeSheetAsync_ReturnsAllTimeSheets()
        {
            // Arrange
            var timesheets = new List<Timesheet>
            {
                new Timesheet { TimesheetId = "TS1", EmployeeId = "E1", ProjectId = "P1", WorkDate = new DateOnly(2025, 10, 1), HoursWorked = 8 },
                new Timesheet { TimesheetId = "TS2", EmployeeId = "E2", ProjectId = "P2", WorkDate = new DateOnly(2025, 10, 2), HoursWorked = 7 }
            };

            _mockRepository.Setup(r => r.GetAllTimeSheetAsync()).ReturnsAsync(timesheets);

            // Act
            var result = await _service.GetAllTimeSheetAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, ((List<Timesheet>)result).Count);
            _mockRepository.Verify(r => r.GetAllTimeSheetAsync(), Times.Once);
        }

        [Fact]
        public async Task GetTimesheetByTimesheetIdAsync_ValidId_ReturnsTimesheet()
        {
            // Arrange
            var request = new TimesheetRequest { TimesheetId = "TS1" };
            var ts = new Timesheet { TimesheetId = "TS1", EmployeeId = "E1", ProjectId = "P1", WorkDate = new DateOnly(2025, 10, 5), HoursWorked = 8 };

            _mockRepository.Setup(r => r.GetTimesheetByTimesheetIdAsync(request)).ReturnsAsync(ts);

            // Act
            var result = await _service.GetTimesheetByTimesheetIdAsync(request);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("TS1", result.TimesheetId);
            _mockRepository.Verify(r => r.GetTimesheetByTimesheetIdAsync(request), Times.Once);
        }

        [Fact]
        public async Task GetTimesheetByTimesheetIdAsync_InvalidId_ReturnsNull()
        {
            // Arrange
            var request = new TimesheetRequest { TimesheetId = "INVALID" };
            _mockRepository.Setup(r => r.GetTimesheetByTimesheetIdAsync(request)).ReturnsAsync((Timesheet?)null);

            // Act
            var result = await _service.GetTimesheetByTimesheetIdAsync(request);

            // Assert
            Assert.Null(result);
            _mockRepository.Verify(r => r.GetTimesheetByTimesheetIdAsync(request), Times.Once);
        }

        [Fact]
        public async Task AddAsync_ValidTimesheet_ReturnsTrue()
        {
            // Arrange
            var ts = new Timesheet { TimesheetId = "TS3", EmployeeId = "E3", ProjectId = "P3", WorkDate = new DateOnly(2025, 10, 6), HoursWorked = 9 };
            _mockRepository.Setup(r => r.AddTimeSheetAsync(ts)).ReturnsAsync(true);

            // Act
            var result = await _service.AddTimeSheetAsync(ts);

            // Assert
            Assert.True(result);
            _mockRepository.Verify(r => r.AddTimeSheetAsync(ts), Times.Once);
        }

        [Fact]
        public async Task UpdateTimeSheetByTimesheetIdAsync_ValidTimesheet_ReturnsTrue()
        {
            // Arrange
            var ts = new Timesheet { TimesheetId = "TS1", EmployeeId = "E1", ProjectId = "P1", WorkDate = new DateOnly(2025, 10, 7), HoursWorked = 8 };
            _mockRepository.Setup(r => r.UpdateTimeSheetByTimesheetIdAsync(ts)).ReturnsAsync(true);

            // Act
            var result = await _service.UpdateTimeSheetByTimesheetIdAsync(ts);

            // Assert
            Assert.True(result);
            _mockRepository.Verify(r => r.UpdateTimeSheetByTimesheetIdAsync(ts), Times.Once);
        }

        [Fact]
        public async Task DeleteTimeSheetByTimesheetIdAsync_ValidRequest_ReturnsTrue()
        {
            // Arrange
            var request = new TimesheetRequest { TimesheetId = "TS1" };
            _mockRepository.Setup(r => r.DeleteTimeSheetByTimesheetIdAsync(request)).ReturnsAsync(true);

            // Act
            var result = await _service.DeleteTimeSheetByTimesheetIdAsync(request);

            // Assert
            Assert.True(result);
            _mockRepository.Verify(r => r.DeleteTimeSheetByTimesheetIdAsync(request), Times.Once);
        }

        [Fact]
        public async Task DeleteTimeSheetByTimesheetIdAsync_InvalidRequest_ReturnsFalse()
        {
            // Arrange
            var request = new TimesheetRequest { TimesheetId = "INVALID" };
            _mockRepository.Setup(r => r.DeleteTimeSheetByTimesheetIdAsync(request)).ReturnsAsync(false);

            // Act
            var result = await _service.DeleteTimeSheetByTimesheetIdAsync(request);

            // Assert
            Assert.False(result);
            _mockRepository.Verify(r => r.DeleteTimeSheetByTimesheetIdAsync(request), Times.Once);
        }
    }
}
