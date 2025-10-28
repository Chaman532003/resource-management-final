using Moq;
using ResourceManagement.Business_logic_layer.Services;
using ResourceManagement.Data_Access_Layer.DTOs;
using ResourceManagement.Data_Access_Layer.Interfaces;
using ResourceManagement.Data_Access_Layer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Task = System.Threading.Tasks.Task;

namespace ResourceManagement.Tests
{
    public class EmployeePerformanceServiceTests
    {
        private readonly Mock<IEmployeePerformanceRepository> _mockRepo;
        private readonly EmployeePerformanceService _service;

        public EmployeePerformanceServiceTests()
        {
            _mockRepo = new Mock<IEmployeePerformanceRepository>();
            _service = new EmployeePerformanceService(_mockRepo.Object);
        }

        [Fact]
        public async Task GetAllPerformancesAsync_ReturnsList()
        {
            var list = new List<EmployeePerformance>
            {
                new EmployeePerformance { EmpPerfId = "EP1", EmployeeId = "E1", Quarter = "Q1", Year = 2025 },
                new EmployeePerformance { EmpPerfId = "EP2", EmployeeId = "E2", Quarter = "Q2", Year = 2025 }
            };

            _mockRepo.Setup(r => r.GetAllEmployeePerformancesAsync()).ReturnsAsync(list);

            var result = await _service.GetAllEmployeePerformancesAsync();

            Assert.NotNull(result);
            Assert.Equal(2, ((List<EmployeePerformance>)result).Count);
        }

        [Fact]
        public async Task GetPerformanceByIdAsync_Valid_ReturnsPerformance()
        {
            var req = new EmployeePerformanceRequest { EmpPerfId = "EP1" };
            var perf = new EmployeePerformance { EmpPerfId = "EP1", EmployeeId = "E1", Quarter = "Q1", Year = 2025 };

            _mockRepo.Setup(r => r.GetEmployeePerformanceByPerformanceIdAsync(req)).ReturnsAsync(perf);

            var result = await _service.GetEmployeePerformanceByPerformanceIdAsync(req);

            Assert.NotNull(result);
            Assert.Equal("EP1", result!.EmpPerfId);
        }

        [Fact]
        public async Task AddPerformanceAsync_Valid_ReturnsTrue()
        {
            var perf = new EmployeePerformance { EmpPerfId = "EP3", EmployeeId = "E3", Quarter = "Q3", Year = 2025 };
            _mockRepo.Setup(r => r.AddEmployeePerformanceAsync(It.IsAny<EmployeePerformance>())).ReturnsAsync(true);

            var result = await _service.AddEmployeePerformanceAsync(perf);

            Assert.True(result);
            _mockRepo.Verify(r => r.AddEmployeePerformanceAsync(perf), Times.Once);
        }

        [Fact]
        public async Task UpdatePerformanceByIdAsync_Valid_ReturnsTrue()
        {
            var perf = new EmployeePerformance { EmpPerfId = "EP1", EmployeeId = "E1", Quarter = "Q4", Year = 2025 };
            _mockRepo.Setup(r => r.UpdateEmployeePerformanceByPerformanceIdAsync(perf)).ReturnsAsync(true);

            var result = await _service.UpdateEmployeePerformanceByPerformanceIdAsync(perf);

            Assert.True(result);
        }

        [Fact]
        public async Task DeletePerformanceByIdAsync_Valid_ReturnsTrue()
        {
            var req = new EmployeePerformanceRequest { EmpPerfId = "EP1" };
            _mockRepo.Setup(r => r.DeleteEmployeePerformanceByPerformanceIdAsync(req)).ReturnsAsync(true);

            var result = await _service.DeleteEmployeePerformanceByPerformanceIdAsync(req);

            Assert.True(result);
        }
    }
}
