using Microsoft.EntityFrameworkCore;
using ResourceManagement.Data_Access_Layer.Interfaces;
using ResourceManagement.Data_Access_Layer.Models;
using ResourceManagement.Data_Access_Layer.Repositories;
using System;
using Task=System.Threading.Tasks.Task;
using Xunit;

namespace ResourceManagement.Tests.Repositories
{
    public class PayrollRepositoryTests
    {
        private readonly ResourceManagementDbContext _context;
        private readonly IPayRollRepository _repository;

        public PayrollRepositoryTests()
        {
            var options = new DbContextOptionsBuilder<ResourceManagementDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new ResourceManagementDbContext(options);
            _repository = new PayRollRepository(_context);
        }

        [Fact]
        public async Task CreatePayRoll_ShouldAddPayrollRecord()
        {
            // Arrange
            var payroll = new Payroll
            {
                PayrollId = "P001",
                EmployeeId = "E001",
                BasicSalary = 40000,
                Bonus = 5000,
                Deductions = 2000,
               
            };

            // Act
            await _repository.CreatePayRollAsync(payroll);
            var result = await _repository.GetPayRollByIdAsync("P001");

            // Assert
            Assert.NotNull(result);
            Assert.Equal("E001", result.EmployeeId);
           
        }

        [Fact]
        public async Task UpdatePayRoll_ShouldModifyExistingRecord()
        {
            // Arrange
            var payroll = new Payroll
            {
                PayrollId = "P002",
                EmployeeId = "E002",
                BasicSalary = 30000,
                Bonus = 2000,
                Deductions = 1000,
                
            };
            await _repository.CreatePayRollAsync(payroll);

            payroll.Bonus = 4000;
          

            // Act
            await _repository.UpdatePayRollAsync(payroll);
            var updated = await _repository.GetPayRollByIdAsync("P002");

            // Assert
            Assert.NotNull(updated);
            Assert.Equal(4000, updated.Bonus);
          
        }

        [Fact]
        public async Task DeletePayRoll_ShouldRemoveRecord()
        {
            // Arrange
            var payroll = new Payroll
            {
                PayrollId = "P003",
                EmployeeId = "E003",
                BasicSalary = 50000,
                Bonus = 3000,
                Deductions = 1000,
               
            };
            await _repository.CreatePayRollAsync(payroll);

            // Act
            await _repository.DeletePayRollAsync("P003");
            var deleted = await _repository.GetPayRollByIdAsync("P003");

            // Assert
            Assert.Null(deleted);
        }

        [Fact]
        public async Task GetPayRollByEmployeeId_ShouldReturnAllRecordsForEmployee()
        {
            // Arrange
            var payroll1 = new Payroll
            {
                PayrollId = "P004",
                EmployeeId = "E004",
                BasicSalary = 25000,
                Bonus = 2000,
                Deductions = 500,
                
            };
            var payroll2 = new Payroll
            {
                PayrollId = "P005",
                EmployeeId = "E004",
                BasicSalary = 27000,
                Bonus = 3000,
                Deductions = 1000,
                
            };

            await _repository.CreatePayRollAsync(payroll1);
            await _repository.CreatePayRollAsync(payroll2);

            // Act
            var result = await _repository.GetPayRollByEmployeeIdAsync("E004");

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count());
        }
    }
}
