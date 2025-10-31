using Microsoft.EntityFrameworkCore;
using ResourceManagement.Data_Access_Layer.Models;
using ResourceManagement.Data_Access_Layer.Repositories;
using System.Linq;
using Task=System.Threading.Tasks.Task;
using Xunit;

namespace ResourceManagement.Tests
{
    public class TimeSheetRepositoryTests
    {
        private async Task<ResourceManagementDbContext> CreateDbContextAsync()
        {
            var options = new DbContextOptionsBuilder<ResourceManagementDbContext>()
                .UseInMemoryDatabase(databaseName: System.Guid.NewGuid().ToString())
                .Options;

            var context = new ResourceManagementDbContext(options);
            await context.Database.EnsureCreatedAsync();
            return context;
        }

        [Fact]
        public async Task AddTimeSheetAsync_ShouldAddSuccessfully()
        {
            var context = await CreateDbContextAsync();
            var repo = new TimeSheetRepository(context);

            var timesheet = new Timesheet
            {
                TimesheetId = "TS001",
                EmployeeId = "E001",
                ProjectId = "P001",
                WorkDate = new DateOnly(2025, 10, 1),
                HoursWorked = 8
            };

            var result = await repo.AddTimeSheetAsync(timesheet);
            var added = await context.Timesheets.FindAsync("TS001");

            Assert.True(result);
            Assert.NotNull(added);
            Assert.Equal("E001", added.EmployeeId);
        }

        [Fact]
        public async Task GetAllTimeSheetAsync_ShouldReturnAllRecords()
        {
            var context = await CreateDbContextAsync();
            context.Timesheets.AddRange(
                new Timesheet { TimesheetId = "TS1", EmployeeId = "E1", ProjectId = "P1", WorkDate = new DateOnly(2025, 10, 1), HoursWorked = 8 },
                new Timesheet { TimesheetId = "TS2", EmployeeId = "E2", ProjectId = "P2", WorkDate = new DateOnly(2025, 10, 2), HoursWorked = 7 }
            );
            await context.SaveChangesAsync();

            var repo = new TimeSheetRepository(context);
            var result = await repo.GetAllTimeSheetAsync();

            Assert.Equal(2, result.Count());
        }

        [Fact]
        public async Task GetTimesheetByTimesheetIdAsync_ShouldReturnCorrectRecord()
        {
            var context = await CreateDbContextAsync();
            context.Timesheets.Add(new Timesheet
            {
                TimesheetId = "TSX",
                EmployeeId = "EX",
                ProjectId = "PX",
                WorkDate = new DateOnly(2025, 10, 3),
                HoursWorked = 6
            });
            await context.SaveChangesAsync();

            var repo = new TimeSheetRepository(context);
            var result = await repo.GetTimesheetByTimesheetIdAsync("TSX");

            Assert.NotNull(result);
            Assert.Equal("EX", result.EmployeeId);
        }

        [Fact]
        public async Task GetTimesheetByTimesheetIdAsync_InvalidId_ShouldReturnNull()
        {
            var context = await CreateDbContextAsync();
            var repo = new TimeSheetRepository(context);

            var result = await repo.GetTimesheetByTimesheetIdAsync("INVALID");

            Assert.Null(result);
        }

        [Fact]
        public async Task UpdateTimeSheetByTimesheetIdAsync_ShouldUpdateSuccessfully()
        {
            var context = await CreateDbContextAsync();
            var ts = new Timesheet
            {
                TimesheetId = "TS123",
                EmployeeId = "E123",
                ProjectId = "P123",
                WorkDate = new DateOnly(2025, 10, 10),
                HoursWorked = 5
            };
            context.Timesheets.Add(ts);
            await context.SaveChangesAsync();

            var repo = new TimeSheetRepository(context);
            ts.HoursWorked = 9;

            var result = await repo.UpdateTimeSheetByTimesheetIdAsync(ts);
            var updated = await context.Timesheets.FindAsync("TS123");

            Assert.True(result);
            Assert.Equal(9, updated.HoursWorked);
        }

        [Fact]
        public async Task DeleteTimeSheetByTimesheetIdAsync_ShouldDeleteSuccessfully()
        {
            var context = await CreateDbContextAsync();
            context.Timesheets.Add(new Timesheet
            {
                TimesheetId = "TSDEL",
                EmployeeId = "EDEL",
                ProjectId = "PDEL",
                WorkDate = new DateOnly(2025, 10, 11),
                HoursWorked = 7
            });
            await context.SaveChangesAsync();

            var repo = new TimeSheetRepository(context);
            var result = await repo.DeleteTimeSheetByTimesheetIdAsync("TSDEL");

            Assert.True(result);
            Assert.Empty(context.Timesheets);
        }

        [Fact]
        public async Task DeleteTimeSheetByTimesheetIdAsync_InvalidId_ShouldReturnFalse()
        {
            var context = await CreateDbContextAsync();
            var repo = new TimeSheetRepository(context);

            var result = await repo.DeleteTimeSheetByTimesheetIdAsync("BADID");

            Assert.False(result);
        }
    }
}
