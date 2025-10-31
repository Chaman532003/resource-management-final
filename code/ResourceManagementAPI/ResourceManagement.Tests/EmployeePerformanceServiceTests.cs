using Microsoft.EntityFrameworkCore;
using ResourceManagement.Data_Access_Layer.DTOs;
using ResourceManagement.Data_Access_Layer.Models;
using ResourceManagement.Data_Access_Layer.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using Task=System.Threading.Tasks.Task;
using Xunit;

namespace ResourceManagement.Tests
{
    public class EmployeePerformanceRepositoryTests
    {
        private readonly ResourceManagementDbContext _context;
        private readonly EmployeePerformanceRepository _repository;

        public EmployeePerformanceRepositoryTests()
        {
            var options = new DbContextOptionsBuilder<ResourceManagementDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new ResourceManagementDbContext(options);
            _repository = new EmployeePerformanceRepository(_context);
        }

        [Fact]
        public async Task AddEmployeePerformanceAsync_AddsRecordToDatabase()
        {
            var performance = new EmployeePerformance
            {
                EmpPerfId = "EP1",
                EmployeeId = "E1",
                Quarter = "Q1",
                Year = 2025,
                CreatedAt = DateTime.UtcNow
            };

            var result = await _repository.AddEmployeePerformanceAsync(performance);

            Assert.NotNull(result);
            Assert.Equal("EP1", result.EmpPerfId);
            Assert.Equal(1, _context.EmployeePerformances.Count());
        }

        [Fact]
        public async Task GetAllEmployeePerformancesAsync_ReturnsAllRecords()
        {
            _context.EmployeePerformances.AddRange(
                new EmployeePerformance { EmpPerfId = "EP1", EmployeeId = "E1", Quarter = "Q1", Year = 2025, CreatedAt = DateTime.UtcNow },
                new EmployeePerformance { EmpPerfId = "EP2", EmployeeId = "E2", Quarter = "Q2", Year = 2025, CreatedAt = DateTime.UtcNow }
            );
            await _context.SaveChangesAsync();

            var result = await _repository.GetAllEmployeePerformancesAsync();

            Assert.NotNull(result);
            Assert.Equal(2, result.Count());
        }

        [Fact]
        public async Task GetEmployeePerformanceByPerformanceIdAsync_ValidId_ReturnsPerformance()
        {
            var performance = new EmployeePerformance
            {
                EmpPerfId = "EP1",
                EmployeeId = "E1",
                Quarter = "Q1",
                Year = 2025,
                CreatedAt = DateTime.UtcNow
            };
            _context.EmployeePerformances.Add(performance);
            await _context.SaveChangesAsync();

            var request = new EmployeePerformanceRequest { EmpPerfId = "EP1" };
            var result = await _repository.GetEmployeePerformanceByPerformanceIdAsync(request);

            Assert.NotNull(result);
            Assert.Equal("EP1", result.EmpPerfId);
        }

        [Fact]
        public async Task UpdateEmployeePerformanceByPerformanceIdAsync_ValidUpdate_ReturnsTrue()
        {
            var performance = new EmployeePerformance
            {
                EmpPerfId = "EP1",
                EmployeeId = "E1",
                Quarter = "Q1",
                Year = 2025,
                CreatedAt = DateTime.UtcNow
            };
            _context.EmployeePerformances.Add(performance);
            await _context.SaveChangesAsync();

            performance.Quarter = "Q2";

            var result = await _repository.UpdateEmployeePerformanceByPerformanceIdAsync(performance);

            Assert.True(result);
            Assert.Equal("Q2", _context.EmployeePerformances.First().Quarter);
        }

        [Fact]
        public async Task DeleteEmployeePerformanceByPerformanceIdAsync_ValidId_ReturnsTrue()
        {
            var performance = new EmployeePerformance
            {
                EmpPerfId = "EP1",
                EmployeeId = "E1",
                Quarter = "Q1",
                Year = 2025,
                CreatedAt = DateTime.UtcNow
            };
            _context.EmployeePerformances.Add(performance);
            await _context.SaveChangesAsync();

            var request = new EmployeePerformanceRequest { EmpPerfId = "EP1" };
            var result = await _repository.DeleteEmployeePerformanceByPerformanceIdAsync(request);

            Assert.True(result);
            Assert.Empty(_context.EmployeePerformances);
        }

        [Fact]
        public async Task DeleteEmployeePerformanceByPerformanceIdAsync_InvalidId_ReturnsFalse()
        {
            var request = new EmployeePerformanceRequest { EmpPerfId = "NON_EXISTENT" };

            var result = await _repository.DeleteEmployeePerformanceByPerformanceIdAsync(request);

            Assert.False(result);
        }
    }
}
