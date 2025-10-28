using Moq;
using ResourceManagement.Business_logic_layer.Interfaces;
using ResourceManagement.Business_logic_layer.Services;
using ResourceManagement.Data_Access_Layer.Interfaces;
using ResourceManagement.Data_Access_Layer.Models;
using System;
using System.Collections.Generic;
using Task = System.Threading.Tasks.Task;
using Xunit;

namespace ResourceManagement.Tests
{
    public class SkillMasterServiceTests
    {
        private readonly Mock<ISkillMasterRepository> _mockRepository;
        private readonly SkillMasterService _service;

        public SkillMasterServiceTests()
        {
            _mockRepository = new Mock<ISkillMasterRepository>();
            _service = new SkillMasterService(_mockRepository.Object);
        }

        [Fact]
        public async Task GetAllSkills_ReturnsListOfSkills()
        {
            // Arrange
            var skills = new List<SkillMaster>
            {
                new SkillMaster { SkillId = "S001", SkillName = "C#" },
                new SkillMaster { SkillId = "S002", SkillName = "Angular" }
            };

            _mockRepository.Setup(r => r.GetAllSkills()).ReturnsAsync(skills);

            // Act
            var result = await _service.GetAllSkills();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, ((List<SkillMaster>)result).Count);
        }

        [Fact]
        public async Task GetSkillById_ValidId_ReturnsSkill()
        {
            // Arrange
            var skillId = "S001";
            var skill = new SkillMaster { SkillId = skillId, SkillName = "React" };

            _mockRepository.Setup(r => r.GetSkillById(skillId)).ReturnsAsync(skill);

            // Act
            var result = await _service.GetSkillById(skillId);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(skillId, result.SkillId);
        }

        [Fact]
        public async Task GetSkillById_InvalidId_ReturnsNull()
        {
            // Arrange
            var skillId = "INVALID";
            _mockRepository.Setup(r => r.GetSkillById(skillId)).ReturnsAsync((SkillMaster?)null);

            // Act
            var result = await _service.GetSkillById(skillId);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task AddSkill_ValidSkill_ReturnsSkill()
        {
            // Arrange
            var skill = new SkillMaster { SkillId = "S003", SkillName = "Python" };
            _mockRepository.Setup(r => r.AddSkill(skill)).ReturnsAsync(skill);

            // Act
            var result = await _service.AddSkill(skill);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Python", result.SkillName);
        }

        [Fact]
        public async Task UpdateSkill_ValidInput_ReturnsUpdatedSkill()
        {
            // Arrange
            var skillId = "S001";
            var updatedSkill = new SkillMaster { SkillId = skillId, SkillName = "Updated Java" };
            _mockRepository.Setup(r => r.UpdateSkill(skillId, updatedSkill)).ReturnsAsync(updatedSkill);

            // Act
            var result = await _service.UpdateSkill(skillId, updatedSkill);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Updated Java", result.SkillName);
        }

        [Fact]
        public async Task DeleteSkill_ValidId_ReturnsTrue()
        {
            // Arrange
            var skillId = "S001";
            _mockRepository.Setup(r => r.DeleteSkill(skillId)).ReturnsAsync(true);

            // Act
            var result = await _service.DeleteSkill(skillId);

            // Assert
            Assert.True(result);
        }

        [Fact]
        public async Task DeleteSkill_InvalidId_ReturnsFalse()
        {
            // Arrange
            var skillId = "INVALID";
            _mockRepository.Setup(r => r.DeleteSkill(skillId)).ReturnsAsync(false);

            // Act
            var result = await _service.DeleteSkill(skillId);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public async Task DeleteSkill_EmptyId_ReturnsFalse()
        {
            // Arrange
            var skillId = string.Empty;

            // Act
            var result = await _service.DeleteSkill(skillId);

            // Assert
            Assert.False(result);
        }
    }
}
