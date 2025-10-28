//usingusing Moq;
using Moq;
using ResourceManagement.Business_logic_layer.Services;
using ResourceManagement.Data_Access_Layer.DTOs;
using ResourceManagement.Data_Access_Layer.Interfaces;
using ResourceManagement.Data_Access_Layer.Models;
using System;
using System.Collections.Generic;
using Task = System.Threading.Tasks.Task;
using Xunit;

namespace ResourceManagement.Tests
{
    public class HolidayServiceTests
    {
        private readonly Mock<IHolidayRepository> _mockRepository;
        private readonly HolidayService _service;

        public HolidayServiceTests()
        {
            _mockRepository = new Mock<IHolidayRepository>();
            _service = new HolidayService(_mockRepository.Object);
        }

        [Fact]
        public async Task GetAllHolidaysAsync_ReturnsListOfHolidays()
        {
            // Arrange
            var holidays = new List<Holiday>
            {
                new Holiday { HolidayId = "H1", HolidayName = "New Year", HolidayDate = new DateOnly(2025, 1, 1) },
                new Holiday { HolidayId = "H2", HolidayName = "Christmas", HolidayDate = new DateOnly(2025, 12, 25) }
            };

            _mockRepository.Setup(r => r.GetAllHolidaysAsync()).ReturnsAsync(holidays);

            // Act
            var result = await _service.GetAllHolidaysAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, ((List<Holiday>)result).Count);
        }

        [Fact]
        public async Task GetHolidayByHolidayIdAsync_ValidRequest_ReturnsHoliday()
        {
            // Arrange
            var request = new HolidayRequest { HolidayId = "H1" };
            var holiday = new Holiday { HolidayId = "H1", HolidayName = "New Year", HolidayDate = new DateOnly(2025, 1, 1) };
<<<<<<< HEAD

            _mockRepository.Setup(r => r.GetHolidayByHolidayIdAsync(request)).ReturnsAsync(holiday);

            // Act
            var result = await _service.GetHolidayByHolidayIdAsync(request);
=======
            _mockRepository.Setup(r => r.GetHolidayAsync("H1")).ReturnsAsync(holiday);

            // Act
            var result = await _service.GetHolidayAsync("H1");
>>>>>>> 9d0d84f521c8c857604951b0dfc9a9b596534474

            // Assert
            Assert.NotNull(result);
            Assert.Equal("H1", result!.HolidayId);
            Assert.Equal("New Year", result.HolidayName);
        }

        [Fact]
        public async Task GetHolidayByHolidayIdAsync_InvalidRequest_ReturnsNull()
        {
            // Arrange
<<<<<<< HEAD
            var request = new HolidayRequest { HolidayId = "INVALID" };
            _mockRepository.Setup(r => r.GetHolidayByHolidayIdAsync(request)).ReturnsAsync((Holiday?)null);

            // Act
            var result = await _service.GetHolidayByHolidayIdAsync(request);
=======
            _mockRepository.Setup(r => r.GetHolidayAsync("INVALID")).ReturnsAsync((Holiday?)null);

            // Act
            var result = await _service.GetHolidayAsync("INVALID");
>>>>>>> 9d0d84f521c8c857604951b0dfc9a9b596534474

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task AddHolidayAsync_ValidHoliday_ReturnsTrue()
        {
            // Arrange
            var holiday = new Holiday
            {
                HolidayId = "H3",
                HolidayName = "Independence Day",
                HolidayDate = new DateOnly(2025, 8, 15)
            };

            _mockRepository.Setup(r => r.AddHolidayAsync(It.IsAny<Holiday>())).ReturnsAsync(true);

            // Act
            var result = await _service.AddHolidayAsync(holiday);

            // Assert
            Assert.True(result);
            Assert.NotEqual(default, holiday.CreatedAt); // CreatedAt should be set
        }

        [Fact]
        public async Task UpdateHolidayByHolidayIdAsync_ValidHoliday_ReturnsTrue()
        {
            // Arrange
            var holiday = new Holiday
            {
                HolidayId = "H1",
                HolidayName = "Updated Holiday",
                HolidayDate = new DateOnly(2025, 5, 1)
            };

            _mockRepository.Setup(r => r.UpdateHolidayByHolidayIdAsync(holiday)).ReturnsAsync(true);

            // Act
            var result = await _service.UpdateHolidayByHolidayIdAsync(holiday);

            // Assert
            Assert.True(result);
        }

        [Fact]
        public async Task UpdateHolidayByHolidayIdAsync_InvalidHoliday_ReturnsFalse()
        {
            // Arrange
            var holiday = new Holiday { HolidayId = "INVALID", HolidayName = "Unknown" };
            _mockRepository.Setup(r => r.UpdateHolidayByHolidayIdAsync(holiday)).ReturnsAsync(false);

            // Act
            var result = await _service.UpdateHolidayByHolidayIdAsync(holiday);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public async Task DeleteHolidayByHolidayIdAsync_ValidRequest_ReturnsTrue()
        {
            // Arrange
            var request = new HolidayRequest { HolidayId = "H1" };
            _mockRepository.Setup(r => r.DeleteHolidayByHolidayIdAsync(request)).ReturnsAsync(true);

            // Act
            var result = await _service.DeleteHolidayByHolidayIdAsync(request);

            // Assert
            Assert.True(result);
        }

        [Fact]
        public async Task DeleteHolidayByHolidayIdAsync_InvalidRequest_ReturnsFalse()
        {
            // Arrange
            var request = new HolidayRequest { HolidayId = "INVALID" };
            _mockRepository.Setup(r => r.DeleteHolidayByHolidayIdAsync(request)).ReturnsAsync(false);

            // Act
            var result = await _service.DeleteHolidayByHolidayIdAsync(request);

            // Assert
            Assert.False(result);
        }
    }
}
