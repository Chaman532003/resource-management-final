
using Moq;
using ResourceManagement.Business_Logic_Layer.Services.Implementations;
using ResourceManagement.Data_Access_Layer.Interfaces;
using ResourceManagement.Data_Access_Layer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;
using Task = System.Threading.Tasks.Task;

namespace ResourceManagement.Tests
{
    public class InternPerformanceServiceTests
    {
        private readonly Mock<IInternPerformanceRepository> _mockRepository;
        private readonly InternPerformanceService _service;

        public InternPerformanceServiceTests()
        {
            _mockRepository = new Mock<IInternPerformanceRepository>();
            _service = new InternPerformanceService(_mockRepository.Object);
        }

        [Fact]
        public async Task GetAllAsync()
        {
           
            var sortColumn = "OverallScore";
            var sortOrder = "asc";
            var performances = new List<InternPerformance>
            {
                new InternPerformance { PerfId = "PERF001", InternId = "INT001", OverallScore = 85 },
                new InternPerformance { PerfId = "PERF002", InternId = "INT002", OverallScore = 90 }
            };
            _mockRepository.Setup(r => r.GetPerformancesAllAsync(sortColumn, sortOrder))
                           .ReturnsAsync(performances);

           
            var result = await _service.GetAllPerformancesAsync(sortColumn, sortOrder);

            
            Assert.NotNull(result);
            Assert.Equal(2, result.Count());
        }

        [Fact]
        public async Task GetAllAsync_NoData_ReturnsEmptyList()
        {
            _mockRepository.Setup(r => r.GetPerformancesAllAsync(It.IsAny<string>(), It.IsAny<string>()))
                           .ReturnsAsync(new List<InternPerformance>());

          
            var result = await _service.GetAllPerformancesAsync("PerfId", "desc");

           
            Assert.Empty(result);
        }

        [Fact]
        public async Task GetByIdAsync_ValidId_ReturnsInternPerformance()
        {
          
            var perfId = "PERF001";
            var performance = new InternPerformance { PerfId = perfId, InternId = "INT001" };
            _mockRepository.Setup(r => r.GetPerformanceByIdAsync(perfId)).ReturnsAsync(performance);

           
            var result = await _service.GetPerformanceByIdAsync(perfId);

            
            Assert.NotNull(result);
            Assert.Equal(perfId, result!.PerfId);
        }

        [Fact]
        public async Task GetByIdAsync_InvalidId_ReturnsNull()
        {
            
            var invalidId = "INVALID";
            _mockRepository.Setup(r => r.GetPerformanceByIdAsync(invalidId))
                           .ReturnsAsync((InternPerformance?)null);

          
            var result = await _service.GetPerformanceByIdAsync(invalidId);

          
            Assert.Null(result);
        }

        [Fact]
        public async Task GetByInternIdAsync_ValidInternId_ReturnsList()
        {
           
            var internId = "INT001";
            var performances = new List<InternPerformance>
            {
                new InternPerformance { PerfId = "PERF001", InternId = internId },
                new InternPerformance { PerfId = "PERF002", InternId = internId }
            };
            _mockRepository.Setup(r => r.GetPerformancesByInternIdAsync(internId))
                           .ReturnsAsync(performances);

           
            var result = await _service.GetPerformancesByInternIdAsync(internId);

            Assert.NotNull(result);
            Assert.Equal(2, result.Count());
        }

        [Fact]
        public async Task GetByInternIdAsync_NoMatches_ReturnsEmptyList()
        {
            _mockRepository.Setup(r => r.GetPerformancesByInternIdAsync(It.IsAny<string>()))
                           .ReturnsAsync(new List<InternPerformance>());

            
            var result = await _service.GetPerformancesByInternIdAsync("UNKNOWN");

            
            Assert.Empty(result);
        }

        [Fact]
        public async Task AddAsync_ValidEntity_ReturnsCreatedEntity()
        {
           
            var newPerf = new InternPerformance
            {
                PerfId = "PERF999",
                InternId = "INT100",
                TechnicalScore = 95
            };
            _mockRepository.Setup(r => r.CreatePerformanceAsync(newPerf)).ReturnsAsync(newPerf);

           
            var result = await _service.CreatePerformanceAsync(newPerf);

           
            Assert.NotNull(result);
            Assert.Equal("PERF999", result.PerfId);
        }

        

        [Fact]
        public async Task UpdateAsync_ValidId_ReturnsUpdatedEntity()
        {
          
            var perfId = "PERF001";
            var updatedPerf = new InternPerformance { PerfId = perfId, OverallScore = 90 };
            _mockRepository.Setup(r => r.UpdatePerformanceAsync(updatedPerf)).ReturnsAsync(updatedPerf);

          
            var result = await _service.UpdatePerformanceAsync(updatedPerf);

           
            Assert.NotNull(result);
            Assert.Equal(90, result!.OverallScore);
        }
        [Fact]
        public async Task UpdateAsync_InvalidId_ReturnsNull()
        {
            var invalidId = "INVALID";
            var entity = new InternPerformance { PerfId = invalidId };
            _mockRepository.Setup(r => r.UpdatePerformanceAsync(entity))
                           .ReturnsAsync((InternPerformance?)null);

            var result = await _service.UpdatePerformanceAsync( entity);

            Assert.Null(result);

            await Task.CompletedTask;
        }


        [Fact]
        public async Task DeleteAsync_ValidId_ReturnsDeletedEntity()
        {
            
            var perfId = "PERF001";
            var deleted = new InternPerformance { PerfId = perfId, InternId = "INT001" };
            _mockRepository.Setup(r => r.DeletePerformanceAsync(perfId)).ReturnsAsync(deleted);

         
            var result = await _service.DeletePerformanceAsync(perfId);

           
            Assert.NotNull(result);
            Assert.Equal(perfId, result.PerfId);
        }

        [Fact]
        public async Task DeleteAsync_InvalidId_ReturnsNull()
        {
            
            _mockRepository.Setup(r => r.DeletePerformanceAsync("INVALID"))
                           .ReturnsAsync((InternPerformance?)null);

           
            var result = await _service.DeletePerformanceAsync("INVALID");

           
            Assert.Null(result);
        }
    }
}

