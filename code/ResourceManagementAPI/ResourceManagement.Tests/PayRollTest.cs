using Moq;
using ResourceManagement.Business_logic_layer.Services;
using ResourceManagement.Business_Logic_Layer.Services.Implementations;
using ResourceManagement.Data_Access_Layer.Interfaces;
using ResourceManagement.Data_Access_Layer.Models;
using ResourceManagement.Data_Access_Layer.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;
using Task = System.Threading.Tasks.Task;

namespace ResourceManagement.Tests
{
    public class PayRollTest
    {
        private readonly Mock<IPayRollRepository> _mockRepository;
        private readonly PayRollService _service;

        public PayRollTest()
        {
            _mockRepository = new Mock<IPayRollRepository>();
            _service = new PayRollService(_mockRepository.Object);
        }

        [Fact]
        public async Task GetAllAsync_ReturnsPayrollList()
        {
            // Arrange
            var sortColumn = "NetPay";
            var sortOrder = "asc";
            var payrolls = new List<Payroll>
            {
                new Payroll { PayrollId = "PAY001", EmployeeId = "EMP001", NetPay = 50000 },
                new Payroll { PayrollId = "PAY002", EmployeeId = "EMP002", NetPay = 60000 }
            };

            _mockRepository.Setup(r => r.GetAllPayRollAsync())
                           .ReturnsAsync(payrolls);

            // Act
            var result = await _service.GetAllPayRollAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count());
        }

        [Fact]
        public async Task GetAllAsync_NoData_ReturnsEmptyList()
        {
            _mockRepository.Setup(r => r.GetAllPayRollAsync())
                           .ReturnsAsync(new List<Payroll>());

            var result = await _service.GetAllPayRollAsync();

            Assert.Empty(result);
        }

        [Fact]
        public async Task GetByIdAsync_ValidId_ReturnsPayroll()
        {
            var payrollId = "PAY001";
            var payroll = new Payroll { PayrollId = payrollId, EmployeeId = "EMP001", NetPay = 45000 };

            _mockRepository.Setup(r => r.GetPayRollByIdAsync(payrollId))
                           .ReturnsAsync(payroll);

            var result = await _service.GetPayRollByIdAsync(payrollId);

            Assert.NotNull(result);
            Assert.Equal(payrollId, result!.PayrollId);
        }

        [Fact]
        public async Task GetByIdAsync_InvalidId_ReturnsNull()
        {
            _mockRepository.Setup(r => r.GetPayRollByIdAsync("INVALID"))
                           .ReturnsAsync((Payroll?)null);

            var result = await _service.GetPayRollByIdAsync("INVALID");

            Assert.Null(result);
        }

        [Fact]
        public async Task GetByEmployeeIdAsync_ValidEmployee_ReturnsList()
        {
            var employeeId = "EMP001";
            var payrolls = new List<Payroll>
            {
                new Payroll { PayrollId = "PAY001", EmployeeId = employeeId },
                new Payroll { PayrollId = "PAY002", EmployeeId = employeeId }
            };

            _mockRepository.Setup(r => r.GetPayRollByEmployeeIdAsync(employeeId))
                           .ReturnsAsync(payrolls);

            var result = await _service.GetPayRollByEmployeeIdAsync(employeeId);

            Assert.NotNull(result);
            Assert.Equal(2, result.Count());
        }

        [Fact]
        public async Task GetByEmployeeIdAsync_NoMatches_ReturnsEmptyList()
        {
            _mockRepository.Setup(r => r.GetPayRollByEmployeeIdAsync(It.IsAny<string>()))
                           .ReturnsAsync(new List<Payroll>());

            var result = await _service.GetPayRollByEmployeeIdAsync("UNKNOWN");

            Assert.Empty(result);
        }

        [Fact]
        public async Task AddAsync_ValidEntity_ReturnsCreatedPayroll()
        {
            var newPayroll = new Payroll
            {
                PayrollId = "PAY999",
                EmployeeId = "EMP100",
                BasicSalary = 40000,
                NetPay = 38000
            };

            _mockRepository.Setup(r => r.CreatePayRollAsync(newPayroll))
                           .ReturnsAsync(newPayroll);

            var result = await _service.CreatePayRollAsync(newPayroll);

            Assert.NotNull(result);
            Assert.Equal("PAY999", result.PayrollId);
        }

        [Fact]
        public async Task UpdateAsync_ValidEntity_ReturnsUpdatedPayroll()
        {
            // Arrange
            var payrollId = "PAY001";
            var existing = new Payroll { PayrollId = payrollId, BasicSalary = 35000 };
            var updated = new Payroll { PayrollId = payrollId, BasicSalary = 40000 };

            _mockRepository.Setup(r => r.GetPayRollByIdAsync(payrollId))
                           .ReturnsAsync(existing);

            _mockRepository.Setup(r => r.UpdatePayRollAsync(updated))
                           .ReturnsAsync(updated);

            // Act
            var result = await _service.UpdatePayRollAsync(updated);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(40000, result.BasicSalary);
        }

        [Fact]
        public async Task UpdateAsync_InvalidId_ReturnsNull()
        {
            var invalid = new Payroll { PayrollId = "INVALID" };

            _mockRepository.Setup(r => r.UpdatePayRollAsync(invalid))
                           .ReturnsAsync((Payroll?)null);

            var result = await _service.UpdatePayRollAsync(invalid);

            Assert.Null(result);
        }

        [Fact]
        public async Task DeleteAsync_ValidId_ReturnsDeletedPayroll()
        {
            var payrollId = "PAY001";
            var deleted = new Payroll { PayrollId = payrollId, EmployeeId = "EMP001" };

            _mockRepository.Setup(r => r.DeletePayRollAsync(payrollId))
                           .ReturnsAsync(deleted);

            var result = await _service.DeletePayRollAsync(payrollId);

            Assert.NotNull(result);
            Assert.Equal(payrollId, result.PayrollId);
        }

        [Fact]
        public async Task DeleteAsync_InvalidId_ReturnsNull()
        {
            _mockRepository.Setup(r => r.DeletePayRollAsync("INVALID"))
                           .ReturnsAsync((Payroll?)null);

            var result = await _service.DeletePayRollAsync("INVALID");

            Assert.Null(result);
        }
    }
}
