using Microsoft.EntityFrameworkCore;
using ResourceManagement.Data_Access_Layer.Interfaces;
using ResourceManagement.Data_Access_Layer.Models;
using ResourceManagement.Data_Access_Layer.Repositories;
using System;
using System.Linq;
using Task=System.Threading.Tasks.Task;
using Xunit;

namespace ResourceManagement.Tests
{
    public class EmployeeSkillRepositoryTests
    {
        private readonly ResourceManagementDbContext _context;
        private readonly EmployeeSkillRepository _repository;

        public EmployeeSkillRepositoryTests()
        {
            var options = new DbContextOptionsBuilder<ResourceManagementDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new ResourceManagementDbContext(options);
            _repository = new EmployeeSkillRepository(_context);
        }

        [Fact]
        public async Task AddEmployeeSkill_AddsRecord()
        {
            var skill = new EmployeeSkill
            {
                EmpSkillId = "ES001",
                EmployeeId = "E001",
                SkillId = "S001",
                ProficiencyLevel = "Beginner",
               
            };

            var added = await _repository.AddEmployeeSkill(skill);

            Assert.NotNull(added);
            Assert.Equal("ES001", added.EmpSkillId);
            Assert.Equal(1, _context.EmployeeSkills.Count());
        }

        [Fact]
        public async Task GetAllEmployeeSkills_ReturnsAll()
        {
            _context.EmployeeSkills.AddRange(
                new EmployeeSkill { EmpSkillId = "ES001", EmployeeId = "E001", SkillId = "S001", ProficiencyLevel = "Beginner" },
                new EmployeeSkill { EmpSkillId = "ES002", EmployeeId = "E002", SkillId = "S002", ProficiencyLevel = "Expert" }
            );
            await _context.SaveChangesAsync();

            var result = await _repository.GetAllEmployeeSkills();

            Assert.NotNull(result);
            Assert.Equal(2, result.Count());
        }

        [Fact]
        public async Task GetEmployeeSkillById_Existing_ReturnsSkill()
        {
            var skill = new EmployeeSkill
            {
                EmpSkillId = "ES001",
                EmployeeId = "E001",
                SkillId = "S001",
                ProficiencyLevel = "Intermediate"
            };
            _context.EmployeeSkills.Add(skill);
            await _context.SaveChangesAsync();

            var result = await _repository.GetEmployeeSkillById("ES001");

            Assert.NotNull(result);
            Assert.Equal("ES001", result.EmpSkillId);
            Assert.Equal("Intermediate", result.ProficiencyLevel);
        }

        [Fact]
        public async Task UpdateEmployeeSkill_UpdatesAndReturnsUpdated()
        {
            var skill = new EmployeeSkill
            {
                EmpSkillId = "ES001",
                EmployeeId = "E001",
                SkillId = "S001",
                ProficiencyLevel = "Beginner"
            };
            _context.EmployeeSkills.Add(skill);
            await _context.SaveChangesAsync();

            skill.ProficiencyLevel = "Advanced";
            var updated = await _repository.UpdateEmployeeSkill(skill);

            Assert.NotNull(updated);
            Assert.Equal("Advanced", _context.EmployeeSkills.First().ProficiencyLevel);
        }

        [Fact]
        public async Task DeleteEmployeeSkill_Existing_ReturnsTrueAndRemoves()
        {
            var skill = new EmployeeSkill
            {
                EmpSkillId = "ES001",
                EmployeeId = "E001",
                SkillId = "S001",
                ProficiencyLevel = "Beginner"
            };
            _context.EmployeeSkills.Add(skill);
            await _context.SaveChangesAsync();

            var result = await _repository.DeleteEmployeeSkill("ES001");

            Assert.True(result);
            Assert.Empty(_context.EmployeeSkills);
        }

        [Fact]
        public async Task DeleteEmployeeSkill_NonExisting_ReturnsFalse()
        {
            var result = await _repository.DeleteEmployeeSkill("NON_EXISTENT");
            Assert.False(result);
        }
    }
}
