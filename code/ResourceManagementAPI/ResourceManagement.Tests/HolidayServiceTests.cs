using Microsoft.EntityFrameworkCore;
using ResourceManagement.Data_Access_Layer.Models;
using ResourceManagement.Data_Access_Layer.Repositories;
using System;
using System.Linq;
using Task=System.Threading.Tasks.Task;
using Xunit;

namespace ResourceManagement.Tests
{
    public class HolidayRepositoryTests
    {
        private readonly ResourceManagementDbContext _context;
        private readonly HolidayRepository _repository;

        public HolidayRepositoryTests()
        {
            var options = new DbContextOptionsBuilder<ResourceManagementDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString()) // unique DB per test
                .Options;

            _context = new ResourceManagementDbContext(options);
            _repository = new HolidayRepository(_context);
        }

        [Fact]
        public async Task AddHolidayAsync_AddsHoliday_ReturnsTrue()
        {
            var holiday = new Holiday
            {
                HolidayId = "H1",
                HolidayName = "New Year",
                HolidayDate = new DateOnly(2025, 1, 1),
                CreatedAt = DateTime.UtcNow
            };

            var result = await _repository.AddHolidayAsync(holiday);

            Assert.True(result);
            Assert.Single(_context.Holidays);
            Assert.Equal("New Year", _context.Holidays.First().HolidayName);
        }

        [Fact]
        public async Task GetAllHolidaysAsync_ReturnsAllHolidays()
        {
            _context.Holidays.AddRange(
                new Holiday { HolidayId = "H1", HolidayName = "New Year", HolidayDate = new DateOnly(2025, 1, 1) },
                new Holiday { HolidayId = "H2", HolidayName = "Christmas", HolidayDate = new DateOnly(2025, 12, 25) }
            );
            await _context.SaveChangesAsync();

            var result = await _repository.GetAllHolidaysAsync();

            Assert.NotNull(result);
            Assert.Equal(2, result.Count());
        }

        [Fact]
        public async Task GetHolidayByHolidayIdAsync_ValidId_ReturnsHoliday()
        {
            var holiday = new Holiday
            {
                HolidayId = "H1",
                HolidayName = "New Year",
                HolidayDate = new DateOnly(2025, 1, 1)
            };
            _context.Holidays.Add(holiday);
            await _context.SaveChangesAsync();

            var result = await _repository.GetHolidayByHolidayIdAsync("H1");

            Assert.NotNull(result);
            Assert.Equal("New Year", result!.HolidayName);
        }

        [Fact]
        public async Task GetHolidayByHolidayIdAsync_InvalidId_ReturnsNull()
        {
            var result = await _repository.GetHolidayByHolidayIdAsync("INVALID");
            Assert.Null(result);
        }

        [Fact]
        public async Task UpdateHolidayByHolidayIdAsync_ValidHoliday_ReturnsTrue()
        {
            var holiday = new Holiday
            {
                HolidayId = "H1",
                HolidayName = "Old Holiday",
                HolidayDate = new DateOnly(2025, 1, 1)
            };
            _context.Holidays.Add(holiday);
            await _context.SaveChangesAsync();

            holiday.HolidayName = "Updated Holiday";
            var result = await _repository.UpdateHolidayByHolidayIdAsync(holiday);

            Assert.True(result);
            Assert.Equal("Updated Holiday", _context.Holidays.First().HolidayName);
        }

        [Fact]
        public async Task DeleteHolidayByHolidayIdAsync_ValidId_ReturnsTrue()
        {
            var holiday = new Holiday
            {
                HolidayId = "H1",
                HolidayName = "To Delete",
                HolidayDate = new DateOnly(2025, 3, 15)
            };
            _context.Holidays.Add(holiday);
            await _context.SaveChangesAsync();

            var result = await _repository.DeleteHolidayByHolidayIdAsync("H1");

            Assert.True(result);
            Assert.Empty(_context.Holidays);
        }

        [Fact]
        public async Task DeleteHolidayByHolidayIdAsync_InvalidId_ReturnsFalse()
        {
            var result = await _repository.DeleteHolidayByHolidayIdAsync("INVALID");
            Assert.False(result);
        }

        [Fact]
        public async Task GetHolidayByHolidayIdAsync_NullOrEmptyId_ReturnsNull()
        {
            var nullResult = await _repository.GetHolidayByHolidayIdAsync(null);
            var emptyResult = await _repository.GetHolidayByHolidayIdAsync(string.Empty);

            Assert.Null(nullResult);
            Assert.Null(emptyResult);
        }
    }
}
