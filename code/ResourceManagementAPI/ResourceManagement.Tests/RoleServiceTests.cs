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
    public class RoleRepositoryTests
    {
        private readonly ResourceManagementDbContext _context;
        private readonly RoleRepository _repository;

        public RoleRepositoryTests()
        {
            // Setup in-memory database
            var options = new DbContextOptionsBuilder<ResourceManagementDbContext>()
                .UseInMemoryDatabase(databaseName: "RoleRepositoryTestsDb")
                .Options;

            _context = new ResourceManagementDbContext(options);
            _context.Database.EnsureDeleted();
            _context.Database.EnsureCreated();

            _repository = new RoleRepository(_context);
        }

        [Fact]
        public async Task AddRole_ShouldAddAndReturnRole()
        {
            var role = new Role { RoleId = "R001", RoleName = "Admin" };

            var result = await _repository.AddRole(role);

            Assert.NotNull(result);
            Assert.Equal("R001", result.RoleId);
            Assert.Single(_context.Roles);
        }

        [Fact]
        public async Task GetAllRoles_ShouldReturnAllRoles()
        {
            _context.Roles.AddRange(
                new Role { RoleId = "R001", RoleName = "Admin" },
                new Role { RoleId = "R002", RoleName = "HR" }
            );
            await _context.SaveChangesAsync();

            var result = await _repository.GetAllRoles();

            Assert.NotNull(result);
            Assert.Equal(2, result.Count());
        }

        [Fact]
        public async Task GetRoleById_ExistingId_ReturnsRole()
        {
            var role = new Role { RoleId = "R003", RoleName = "Developer" };
            _context.Roles.Add(role);
            await _context.SaveChangesAsync();

            var result = await _repository.GetRoleById("R003");

            Assert.NotNull(result);
            Assert.Equal("Developer", result.RoleName);
        }

        [Fact]
        public async Task GetRoleById_InvalidId_ReturnsNull()
        {
            var result = await _repository.GetRoleById("INVALID");

            Assert.Null(result);
        }

        [Fact]
        public async Task UpdateRole_ExistingRole_ReturnsUpdatedRole()
        {
            var role = new Role { RoleId = "R004", RoleName = "Tester" };
            _context.Roles.Add(role);
            await _context.SaveChangesAsync();

            var updatedRole = new Role { RoleId = "R004", RoleName = "QA Engineer" };
            var result = await _repository.UpdateRole(updatedRole);

            Assert.NotNull(result);
            Assert.Equal("QA Engineer", result.RoleName);
        }

        [Fact]
        public async Task UpdateRole_NonExistingRole_ReturnsNull()
        {
            var role = new Role { RoleId = "R999", RoleName = "Ghost" };

            var result = await _repository.UpdateRole(role);

            Assert.Null(result);
        }

        [Fact]
        public async Task DeleteRole_ExistingId_ReturnsTrue()
        {
            var role = new Role { RoleId = "R005", RoleName = "Intern" };
            _context.Roles.Add(role);
            await _context.SaveChangesAsync();

            var result = await _repository.DeleteRole("R005");

            Assert.True(result);
            Assert.Empty(_context.Roles.Where(r => r.RoleId == "R005"));
        }

        [Fact]
        public async Task DeleteRole_NonExistingId_ReturnsFalse()
        {
            var result = await _repository.DeleteRole("R888");

            Assert.False(result);
        }
    }
}
