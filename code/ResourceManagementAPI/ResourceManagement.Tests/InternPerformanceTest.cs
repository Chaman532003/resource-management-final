using Microsoft.EntityFrameworkCore;
using ResourceManagement.Data_Access_Layer.Models;
using ResourceManagement.Data_Access_Layer.Repositories;
using System.Collections.Generic;
using System.Linq;
using Task=System.Threading.Tasks.Task;
using Xunit;

namespace ResourceManagement.Tests
{
    public class InternPerformanceRepositoryTests
    {
        private readonly ResourceManagementDbContext _context;
        private readonly InternPerformanceRepository _repository;

        public InternPerformanceRepositoryTests()
        {
            var options = new DbContextOptionsBuilder<ResourceManagementDbContext>()
                .UseInMemoryDatabase(databaseName: "TestDb")
                .Options;

            _context = new ResourceManagementDbContext(options);
            _repository = new InternPerformanceRepository(_context);
        }

        [Fact]
        public async Task CreatePerformanceAsync_ShouldAddPerformance()
        {
            // Arrange
            var performance = new InternPerformance
            {
                PerfId = "PERF001",
                InternId = "EMP001",
                TechnicalScore = 85,
               
            };

            // Act
            var result = await _repository.CreatePerformanceAsync(performance);
            var performances = await _context.InternPerformances.ToListAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Single(performances);
            Assert.Equal("EMP001", performances.First().InternId);
        }

        [Fact]
        public async Task GetPerformanceByIdAsync_ShouldReturnPerformance()
        {
            // Arrange
            var performance = new InternPerformance
            {
                PerfId = "PERF002",
                InternId = "EMP002",
                TechnicalScore = 90,
               
            };
            _context.InternPerformances.Add(performance);
            await _context.SaveChangesAsync();

            // Act
            var result = await _repository.GetPerformanceByIdAsync("PERF002");

            // Assert
            Assert.NotNull(result);
            Assert.Equal(90,result.TechnicalScore);
        }

        [Fact]
        public async Task GetPerformancesAllAsync_ShouldReturnAll()
        {
            // Arrange
            _context.InternPerformances.AddRange(
                new InternPerformance { PerfId = "PERF003", InternId = "EMP003", TechnicalScore = 80 },
                new InternPerformance { PerfId = "PERF004", InternId = "EMP004", TechnicalScore = 70 }
            );
            await _context.SaveChangesAsync();

            // Act
            var result = await _repository.GetPerformancesAllAsync("TechnicalScore", "ASC");

            // Assert
            Assert.NotEmpty(result);
            Assert.Equal(2, result.Count());
        }

        [Fact]
        public async Task UpdatePerformanceAsync_ShouldUpdateSuccessfully()
        {
            // Arrange
            var performance = new InternPerformance
            {
                PerfId = "PERF005",
                InternId = "EMP005",
                TechnicalScore = 60,
                
            };
            _context.InternPerformances.Add(performance);
            await _context.SaveChangesAsync();

            performance.TechnicalScore = 95;

            // Act
            var updated = await _repository.UpdatePerformanceAsync(performance);
            var result = await _context.InternPerformances.FindAsync("PERF005");

            // Assert
            Assert.NotNull(updated);
            Assert.Equal(95, result!.TechnicalScore);
        }

        [Fact]
        public async Task DeletePerformanceAsync_ShouldRemoveSuccessfully()
        {
            // Arrange
            var performance = new InternPerformance
            {
                PerfId = "PERF006",
                InternId = "EMP006",
                TechnicalScore = 75,
               
            };
            _context.InternPerformances.Add(performance);
            await _context.SaveChangesAsync();

            // Act
            var deleted = await _repository.DeletePerformanceAsync("PERF006");
            var exists = await _context.InternPerformances.FindAsync("PERF006");

            // Assert
            Assert.NotNull(deleted);
            Assert.Null(exists);
        }
    }
}
