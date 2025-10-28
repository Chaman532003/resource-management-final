using Moq;
using ResourceManagement.Business_logic_layer.Services;
using ResourceManagement.Data_Access_Layer.Interfaces;
using ResourceManagement.Data_Access_Layer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Task=System.Threading.Tasks.Task;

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
            var ts = new Timesheet { TimesheetId = "TS1", EmployeeId = "E1", ProjectId = "P1", WorkDate = new DateOnly(2025, 10, 5), HoursWorked = 8 };
            _mockRepository.Setup(r => r.GetTimesheetByTimesheetIdAsync(ts)).ReturnsAsync(ts);

            // Act
            var result = await _service.GetTimesheetByTimesheetIdAsync(ts);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("TS1", result.TimesheetId);
            _mockRepository.Verify(r => r.GetTimesheetByTimesheetIdAsync(ts), Times.Once);
        }

        [Fact]
        public async Task GetTimesheetByTimesheetIdAsync_InvalidId_ReturnsNull()
        {
            // Arrange
            var ts = new Timesheet { TimesheetId = "INVALID" };
            _mockRepository.Setup(r => r.GetTimesheetByTimesheetIdAsync(ts)).ReturnsAsync((Timesheet?)null);

            // Act
            var result = await _service.GetTimesheetByTimesheetIdAsync(ts);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task AddAsync_ValidTimesheet_ReturnsTrue()
        {
            // Arrange
            var ts = new Timesheet { TimesheetId = "TS3", EmployeeId = "E3", ProjectId = "P3", WorkDate = new DateOnly(2025, 10, 6), HoursWorked = 9 };
            _mockRepository.Setup(r => r.AddAsync(ts)).ReturnsAsync(true);

            // Act
            var result = await _service.AddAsync(ts);

            // Assert
            Assert.True(result);
            _mockRepository.Verify(r => r.AddAsync(ts), Times.Once);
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
        public async Task DeleteTimeSheetByTimesheetAsync_ValidTimesheet_ReturnsTrue()
        {
            // Arrange
            var ts = new Timesheet { TimesheetId = "TS1" };
            _mockRepository.Setup(r => r.DeleteTimeSheetByTimesheetIdAsync(ts)).ReturnsAsync(true);

            // Act
            var result = await _service.DeleteTimeSheetByTimesheetIdAsync(ts);

            // Assert
            Assert.True(result);
            _mockRepository.Verify(r => r.DeleteTimeSheetByTimesheetIdAsync(ts), Times.Once);
        }

        [Fact]
        public async Task DeleteTimeSheetByTimesheetAsync_InvalidTimesheet_ReturnsFalse()
        {
            // Arrange
            var ts = new Timesheet { TimesheetId = "INVALID" };
            _mockRepository.Setup(r => r.DeleteTimeSheetByTimesheetIdAsync(ts)).ReturnsAsync(false);

            // Act
            var result = await _service.DeleteTimeSheetByTimesheetIdAsync(ts);

            // Assert
            Assert.False(result);
        }
    }
}
