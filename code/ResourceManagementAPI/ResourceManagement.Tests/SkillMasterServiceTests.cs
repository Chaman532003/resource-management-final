using Microsoft.EntityFrameworkCore;
using ResourceManagement.Data_Access_Layer.Interfaces;
using ResourceManagement.Data_Access_Layer.Models;
using ResourceManagement.Data_Access_Layer.Repositories;
using System.Collections.Generic;
using System.Linq;
using Task=System.Threading.Tasks.Task;
using Xunit;

namespace ResourceManagement.Tests
{
    public class SkillMasterRepositoryTests
    {
        private async Task<ResourceManagementDbContext> GetDbContextAsync()
        {
            var options = new DbContextOptionsBuilder<ResourceManagementDbContext>()
                .UseInMemoryDatabase(databaseName: System.Guid.NewGuid().ToString())
                .Options;

            var context = new ResourceManagementDbContext(options);
            await context.Database.EnsureCreatedAsync();
            return context;
        }

        [Fact]
        public async Task AddSkill_ShouldAddSkill()
        {
            // Arrange
            var context = await GetDbContextAsync();
            var repo = new SkillMasterRepository(context);

            var skill = new SkillMaster { SkillId = "S001", SkillName = "C#", Category = "Backend" };

            // Act
            var result = await repo.AddSkill(skill);
            var added = await context.SkillMasters.FindAsync("S001");

            // Assert
            Assert.NotNull(result);
            Assert.Equal("C#", added.SkillName);
        }

        [Fact]
        public async Task GetAllSkills_ShouldReturnAllSkills()
        {
            // Arrange
            var context = await GetDbContextAsync();
            context.SkillMasters.AddRange(
                new SkillMaster { SkillId = "S001", SkillName = "Java" },
                new SkillMaster { SkillId = "S002", SkillName = "React" }
            );
            await context.SaveChangesAsync();

            var repo = new SkillMasterRepository(context);

            // Act
            var result = await repo.GetAllSkills();

            // Assert
            Assert.Equal(2, result.Count());
        }

        [Fact]
        public async Task GetSkillById_ShouldReturnCorrectSkill()
        {
            // Arrange
            var context = await GetDbContextAsync();
            context.SkillMasters.Add(new SkillMaster { SkillId = "S010", SkillName = "Angular" });
            await context.SaveChangesAsync();

            var repo = new SkillMasterRepository(context);

            // Act
            var result = await repo.GetSkillById("S010");

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Angular", result.SkillName);
        }

        [Fact]
        public async Task GetSkillById_InvalidId_ShouldReturnNull()
        {
            // Arrange
            var context = await GetDbContextAsync();
            var repo = new SkillMasterRepository(context);

            // Act
            var result = await repo.GetSkillById("INVALID");

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task UpdateSkill_ShouldUpdateExistingSkill()
        {
            // Arrange
            var context = await GetDbContextAsync();
            var skill = new SkillMaster { SkillId = "S100", SkillName = "Old Name", Category = "Test" };
            context.SkillMasters.Add(skill);
            await context.SaveChangesAsync();

            var repo = new SkillMasterRepository(context);
            skill.SkillName = "Updated Name";

            // Act
            var result = await repo.UpdateSkill(skill);
            var updated = await context.SkillMasters.FindAsync("S100");

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Updated Name", updated.SkillName);
        }

        [Fact]
        public async Task UpdateSkill_InvalidId_ShouldReturnNull()
        {
            // Arrange
            var context = await GetDbContextAsync();
            var repo = new SkillMasterRepository(context);
            var skill = new SkillMaster { SkillId = "S999", SkillName = "Nonexistent" };

            // Act
            var result = await repo.UpdateSkill(skill);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task DeleteSkill_ValidId_ShouldReturnTrue()
        {
            // Arrange
            var context = await GetDbContextAsync();
            context.SkillMasters.Add(new SkillMaster { SkillId = "S005", SkillName = "Python" });
            await context.SaveChangesAsync();

            var repo = new SkillMasterRepository(context);

            // Act
            var result = await repo.DeleteSkill("S005");

            // Assert
            Assert.True(result);
            Assert.Empty(context.SkillMasters);
        }

        [Fact]
        public async Task DeleteSkill_InvalidId_ShouldReturnFalse()
        {
            // Arrange
            var context = await GetDbContextAsync();
            var repo = new SkillMasterRepository(context);

            // Act
            var result = await repo.DeleteSkill("INVALID");

            // Assert
            Assert.False(result);
        }
    }
}
