using Microsoft.EntityFrameworkCore;
using ResourceManagement.Data_Access_Layer.Models;
using ResourceManagement.Data_Access_Layer.Repositories;
using System.Collections.Generic;
using System.Linq;
using Task=System.Threading.Tasks.Task;
using Xunit;

namespace ResourceManagement.Tests
{
    public class ProjectRepositoryTests
    {
        private readonly DbContextOptions<ResourceManagementDbContext> _options;

        public ProjectRepositoryTests()
        {
            // Create in-memory database for testing
            _options = new DbContextOptionsBuilder<ResourceManagementDbContext>()
                .UseInMemoryDatabase(databaseName: "TestDB_" + System.Guid.NewGuid())
                .Options;
        }

        [Fact]
        public async Task GetAllProjectsAsync_ShouldReturnAllProjects()
        {
            using (var context = new ResourceManagementDbContext(_options))
            {
                context.Projects.AddRange(
                    new Project { ProjId = "P1", Name = "Alpha" },
                    new Project { ProjId = "P2", Name = "Beta" }
                );
                await context.SaveChangesAsync();
            }

            using (var context = new ResourceManagementDbContext(_options))
            {
                var repo = new ProjectRepository(context);

                // Act
                var result = await repo.GetAllProjectsAsync();

                // Assert
                Assert.Equal(2, result.Count());
            }
        }

        [Fact]
        public async Task GetProjectByIdAsync_ShouldReturnProject_WhenExists()
        {
            using (var context = new ResourceManagementDbContext(_options))
            {
                context.Projects.Add(new Project { ProjId = "P1", Name = "Alpha" });
                await context.SaveChangesAsync();
            }

            using (var context = new ResourceManagementDbContext(_options))
            {
                var repo = new ProjectRepository(context);

                // Act
                var project = await repo.GetProjectByIdAsync("P1");

                // Assert
                Assert.NotNull(project);
                Assert.Equal("Alpha", project.Name);
            }
        }

        [Fact]
        public async Task AddProjectAsync_ShouldAddProjectSuccessfully()
        {
            using (var context = new ResourceManagementDbContext(_options))
            {
                var repo = new ProjectRepository(context);
                var project = new Project { ProjId = "P1", Name = "New Project" };

                // Act
                await repo.AddProjectAsync(project);
            }

            using (var context = new ResourceManagementDbContext(_options))
            {
                // Assert
                var added = await context.Projects.FirstOrDefaultAsync(p => p.ProjId == "P1");
                Assert.NotNull(added);
                Assert.Equal("New Project", added.Name);
            }
        }

        [Fact]
        public async Task UpdateProjectAsync_ShouldUpdateExistingProject()
        {
            using (var context = new ResourceManagementDbContext(_options))
            {
                context.Projects.Add(new Project { ProjId = "P1", Name = "Old Name" });
                await context.SaveChangesAsync();
            }

            using (var context = new ResourceManagementDbContext(_options))
            {
                var repo = new ProjectRepository(context);
                var updatedProject = new Project { ProjId = "P1", Name = "Updated Name" };

                // Act
                var result = await repo.UpdateProjectAsync(updatedProject);

                // Assert
                Assert.NotNull(result);
                Assert.Equal("Updated Name", result.Name);
            }
        }

        [Fact]
        public async Task DeleteProjectAsync_ShouldRemoveProject_WhenExists()
        {
            using (var context = new ResourceManagementDbContext(_options))
            {
                context.Projects.Add(new Project { ProjId = "P1", Name = "To Delete" });
                await context.SaveChangesAsync();
            }

            using (var context = new ResourceManagementDbContext(_options))
            {
                var repo = new ProjectRepository(context);

                // Act
                var deleted = await repo.DeleteProjectAsync("P1");

                // Assert
                Assert.True(deleted);
                Assert.Empty(context.Projects);
            }
        }

        [Fact]
        public async Task DeleteProjectAsync_ShouldReturnFalse_WhenNotExists()
        {
            using (var context = new ResourceManagementDbContext(_options))
            {
                var repo = new ProjectRepository(context);

                // Act
                var deleted = await repo.DeleteProjectAsync("InvalidId");

                // Assert
                Assert.False(deleted);
            }
        }
    }
}
