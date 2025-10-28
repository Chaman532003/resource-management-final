using Moq;
using ResourceManagement.Business_logic_layer.Services;
using ResourceManagement.Data_Access_Layer.Interfaces;
using ResourceManagement.Data_Access_Layer.Models;
using System;
using System.Collections.Generic;
using Task= System.Threading.Tasks.Task;
using Xunit;

namespace ResourceManagement.Tests
{
    public class EmployeeSkillServiceTests
    {
        private readonly Mock<IEmployeeSkillRepository> _mockRepository;
        private readonly EmployeeSkillService _service;

        public EmployeeSkillServiceTests()
        {
            _mockRepository = new Mock<IEmployeeSkillRepository>();
            _service = new EmployeeSkillService(_mockRepository.Object);
        }

        [Fact]
        public async Task GetAllEmployeeSkills_ReturnsListOfEmployeeSkills()
        {
            // Arrange
            var empSkills = new List<EmployeeSkill>
            {
                new EmployeeSkill { EmpSkillId = "ES001", EmployeeId = "E001", SkillId = "S001", ProficiencyLevel = "Beginner" },
                new EmployeeSkill { EmpSkillId = "ES002", EmployeeId = "E002", SkillId = "S002", ProficiencyLevel = "Expert" }
            };

            _mockRepository.Setup(r => r.GetAllEmployeeSkills()).ReturnsAsync(empSkills);

            // Act
            var result = await _service.GetAllEmployeeSkills();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, ((List<EmployeeSkill>)result).Count);
        }

        [Fact]
        public async Task GetEmployeeSkillById_ValidId_ReturnsEmployeeSkill()
        {
            // Arrange
            var empSkillId = "ES001";
            var empSkill = new EmployeeSkill { EmpSkillId = empSkillId, EmployeeId = "E001", SkillId = "S001", ProficiencyLevel = "Intermediate" };

            _mockRepository.Setup(r => r.GetEmployeeSkillById(empSkillId)).ReturnsAsync(empSkill);

            // Act
            var result = await _service.GetEmployeeSkillById(empSkillId);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(empSkillId, result.EmpSkillId);
        }

        [Fact]
        public async Task GetEmployeeSkillById_InvalidId_ReturnsNull()
        {
            // Arrange
            var empSkillId = "INVALID";
            _mockRepository.Setup(r => r.GetEmployeeSkillById(empSkillId)).ReturnsAsync((EmployeeSkill?)null);

            // Act
            var result = await _service.GetEmployeeSkillById(empSkillId);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task AddEmployeeSkill_ValidData_ReturnsEmployeeSkill()
        {
            // Arrange
            var empSkill = new EmployeeSkill
            {
                EmpSkillId = "ES003",
                EmployeeId = "E003",
                SkillId = "S003",
                ProficiencyLevel = "Advanced"
            };

            _mockRepository.Setup(r => r.AddEmployeeSkill(empSkill)).ReturnsAsync(empSkill);

            // Act
            var result = await _service.AddEmployeeSkill(empSkill);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Advanced", result.ProficiencyLevel);
        }

        [Fact]
        public async Task UpdateEmployeeSkill_ValidInput_ReturnsUpdatedEmployeeSkill()
        {
            // Arrange
            var updatedSkill = new EmployeeSkill
            {
                EmpSkillId = "ES001",
                EmployeeId = "E001",
                SkillId = "S001",
                ProficiencyLevel = "Expert"
            };

            _mockRepository.Setup(r => r.UpdateEmployeeSkill(updatedSkill)).ReturnsAsync(updatedSkill);

            // Act
            var result = await _service.UpdateEmployeeSkill(updatedSkill);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Expert", result.ProficiencyLevel);
        }

        [Fact]
        public async Task DeleteEmployeeSkill_ValidId_ReturnsTrue()
        {
            // Arrange
            var empSkillId = "ES001";
            _mockRepository.Setup(r => r.DeleteEmployeeSkill(empSkillId)).ReturnsAsync(true);

            // Act
            var result = await _service.DeleteEmployeeSkill(empSkillId);

            // Assert
            Assert.True(result);
        }

        [Fact]
        public async Task DeleteEmployeeSkill_InvalidId_ReturnsFalse()
        {
            // Arrange
            var empSkillId = "INVALID";
            _mockRepository.Setup(r => r.DeleteEmployeeSkill(empSkillId)).ReturnsAsync(false);

            // Act
            var result = await _service.DeleteEmployeeSkill(empSkillId);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public async Task DeleteEmployeeSkill_EmptyId_ReturnsFalse()
        {
            // Arrange
            var empSkillId = string.Empty;

            // Act
            var result = await _service.DeleteEmployeeSkill(empSkillId);

            // Assert
            Assert.False(result);
        }
    }
}
