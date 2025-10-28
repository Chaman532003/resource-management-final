//using Moq;
//using ResourceManagement.Business_logic_layer.Services;
//using ResourceManagement.Data_Access_Layer.Interfaces;
//using ResourceManagement.Data_Access_Layer.Models;
//using Task = System.Threading.Tasks.Task;

//namespace ResourceManagement.Tests
//{
//    public class AlertsServiceTests
//    {
//        private readonly Mock<IAlertsRepository> _mockRepository;
//        private readonly AlertsService _service;

//        public AlertsServiceTests()
//        {
//            _mockRepository = new Mock<IAlertsRepository>();
//            _service = new AlertsService(_mockRepository.Object);
//        }

//        [Fact]
//        public async Task GetAllAlertsAsync_ReturnsListOfAlerts()
//        {
//            // Arrange
//            var alerts = new List<Alert>
//            {
//                new Alert { AlertId = "A1", EmployeeId = "EMP001", AlertType = "Info", Message = "Test Alert 1" },
//                new Alert { AlertId = "A2", EmployeeId = "EMP002", AlertType = "Warning", Message = "Test Alert 2" }
//            };
//            _mockRepository.Setup(r => r.GetAllAlertsAsync()).ReturnsAsync(alerts);

//            // Act
//            var result = await _service.GetAllAlertsAsync();

//            // Assert
//            Assert.NotNull(result);
//            Assert.Equal(2, ((List<Alert>)result).Count);
//        }

//        [Fact]
//        public async Task GetAlertByIdAsync_ValidId_ReturnsAlert()
//        {
//            // Arrange
//            var alert = new Alert { AlertId = "A1", EmployeeId = "EMP001", AlertType = "Info", Message = "Test Alert 1" };
//            _mockRepository.Setup(r => r.GetAlertByIdAsync("A1")).ReturnsAsync(alert);

//            // Act
//            var result = await _service.GetAlertByIdAsync("A1");

//            // Assert
//            Assert.NotNull(result);
//            Assert.Equal("A1", result!.AlertId);
//            Assert.Equal("EMP001", result.EmployeeId);
//        }

//        [Fact]
//        public async Task GetAlertByIdAsync_InvalidId_ReturnsNull()
//        {
//            // Arrange
//            _mockRepository.Setup(r => r.GetAlertByIdAsync("INVALID")).ReturnsAsync((Alert?)null);

//            // Act
//            var result = await _service.GetAlertByIdAsync("INVALID");

//            // Assert
//            Assert.Null(result);
//        }

//        [Fact]
//        public async Task AddAlertAsync_ValidAlert_ReturnsTrue()
//        {
//            // Arrange
//            var alert = new Alert { AlertId = "A3", EmployeeId = "EMP003", AlertType = "Critical", Message = "Test Alert 3" };
//            _mockRepository.Setup(r => r.AddAlertAsync(It.IsAny<Alert>())).ReturnsAsync(true);

//            // Act
//            var result = await _service.AddAlertAsync(alert);

//            // Assert
//            Assert.True(result);
//            Assert.NotNull(alert.CreatedAt); // Ensure CreatedAt is set
//        }

//        [Fact]
//        public async Task DeleteAlertAsync_ValidId_ReturnsTrue()
//        {
//            // Arrange
//            var id = "A1";
//            _mockRepository.Setup(r => r.DeleteAlertAsync(id)).ReturnsAsync(true);

//            // Act
//            var result = await _service.DeleteAlertAsync(id);

//            // Assert
//            Assert.True(result);
//        }

//        [Fact]
//        public async Task DeleteAlertAsync_EmptyId_ReturnsFalse()
//        {
//            // Arrange
//            var id = "";

//            // Act
//            var result = await _service.DeleteAlertAsync(id);

//            // Assert
//            Assert.False(result);
//        }
//    }
//}
