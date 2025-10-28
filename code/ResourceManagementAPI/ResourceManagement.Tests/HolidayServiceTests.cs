//using Moq;
//using ResourceManagement.Business_logic_layer.Services;
//using ResourceManagement.Data_Access_Layer.Interfaces;
//using ResourceManagement.Data_Access_Layer.Models;
//using Task = System.Threading.Tasks.Task;

//namespace ResourceManagement.Tests
//{
//    public class HolidayServiceTests
//    {
//        private readonly Mock<IHolidayRepository> _mockRepository;
//        private readonly HolidayService _service;

//        public HolidayServiceTests()
//        {
//            _mockRepository = new Mock<IHolidayRepository>();
//            _service = new HolidayService(_mockRepository.Object);
//        }

//        [Fact]
//        public async Task GetAllHolidaysAsync_ReturnsListOfHolidays()
//        {
//            // Arrange
//            var holidays = new List<Holiday>
//            {
//                new Holiday { HolidayId = "H1", HolidayName = "New Year", HolidayDate = new DateOnly(2025, 1, 1) },
//                new Holiday { HolidayId = "H2", HolidayName = "Christmas", HolidayDate = new DateOnly(2025, 12, 25) }
//            };
//            _mockRepository.Setup(r => r.GetAllHolidaysAsync()).ReturnsAsync(holidays);

//            // Act
//            var result = await _service.GetAllHolidaysAsync();

//            // Assert
//            Assert.NotNull(result);
//            Assert.Equal(2, ((List<Holiday>)result).Count);
//        }

//        [Fact]
//        public async Task GetHolidayByIdAsync_ValidId_ReturnsHoliday()
//        {
//            // Arrange
//            var holiday = new Holiday { HolidayId = "H1", HolidayName = "New Year", HolidayDate = new DateOnly(2025, 1, 1) };
//            _mockRepository.Setup(r => r.GetHolidayByIdAsync("H1")).ReturnsAsync(holiday);

//            // Act
//            var result = await _service.GetHolidayByIdAsync("H1");

//            // Assert
//            Assert.NotNull(result);
//            Assert.Equal("H1", result!.HolidayId);
//            Assert.Equal("New Year", result.HolidayName);
//        }

//        [Fact]
//        public async Task GetHolidayByIdAsync_InvalidId_ReturnsNull()
//        {
//            // Arrange
//            _mockRepository.Setup(r => r.GetHolidayByIdAsync("INVALID")).ReturnsAsync((Holiday?)null);

//            // Act
//            var result = await _service.GetHolidayByIdAsync("INVALID");

//            // Assert
//            Assert.Null(result);
//        }

//        [Fact]
//        public async Task AddHolidayAsync_ValidHoliday_ReturnsTrue()
//        {
//            // Arrange
//            var holiday = new Holiday { HolidayId = "H3", HolidayName = "Independence Day", HolidayDate = new DateOnly(2025, 8, 15) };
//            _mockRepository.Setup(r => r.AddHolidayAsync(It.IsAny<Holiday>())).ReturnsAsync(true);

//            // Act
//            var result = await _service.AddHolidayAsync(holiday);

//            // Assert
//            Assert.True(result);
//            Assert.NotNull(holiday.CreatedAt); // Ensure CreatedAt is set
//        }

//        [Fact]
//        public async Task UpdateHolidayAsync_ValidHoliday_ReturnsTrue()
//        {
//            // Arrange
//            var holiday = new Holiday { HolidayId = "H1", HolidayName = "Updated Holiday", HolidayDate = new DateOnly(2025, 5, 1) };
//            _mockRepository.Setup(r => r.UpdateHolidayAsync(holiday)).ReturnsAsync(true);

//            // Act
//            var result = await _service.UpdateHolidayAsync(holiday);

//            // Assert
//            Assert.True(result);
//        }

//        [Fact]
//        public async Task DeleteHolidayAsync_ValidId_ReturnsTrue()
//        {
//            // Arrange
//            var id = "H1";
//            _mockRepository.Setup(r => r.DeleteHolidayAsync(id)).ReturnsAsync(true);

//            // Act
//            var result = await _service.DeleteHolidayAsync(id);

//            // Assert
//            Assert.True(result);
//        }

//        [Fact]
//        public async Task DeleteHolidayAsync_EmptyId_ReturnsFalse()
//        {
//            // Arrange
//            var id = "";

//            // Act
//            var result = await _service.DeleteHolidayAsync(id);

//            // Assert
//            Assert.False(result);
//        }
//    }
//}
