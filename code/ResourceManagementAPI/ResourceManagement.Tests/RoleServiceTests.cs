using Moq;
using ResourceManagement.Business_logic_layer.Interfaces;
using ResourceManagement.Business_logic_layer.Services;
using ResourceManagement.Data_Access_Layer.Interfaces;
using ResourceManagement.Data_Access_Layer.Models;
using System.Collections.Generic;
using Task=System.Threading.Tasks.Task;
using Xunit;

namespace ResourceManagement.Tests
{
    public class RoleServiceTests
    {
        private readonly Mock<IRoleRepository> _mockRepository;
        private readonly RoleService _service;

        public RoleServiceTests()
        {
            _mockRepository = new Mock<IRoleRepository>();
            _service = new RoleService(_mockRepository.Object);
        }

        [Fact]
        public async Task GetAllRoles_ReturnsListOfRoles()
        {
            // Arrange
            var roles = new List<Role>
            {
                new Role { RoleId = "R001", RoleName = "Admin" },
                new Role { RoleId = "R002", RoleName = "HR" }
            };

            _mockRepository.Setup(r => r.GetAllRoles()).ReturnsAsync(roles);

            // Act
            var result = await _service.GetAllRoles();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, ((List<Role>)result).Count);
        }

        [Fact]
        public async Task GetRoleById_ValidId_ReturnsRole()
        {
            // Arrange
            var roleId = "R001";
            var role = new Role { RoleId = roleId, RoleName = "Admin" };

            _mockRepository.Setup(r => r.GetRoleById(roleId)).ReturnsAsync(role);

            // Act
            var result = await _service.GetRoleById(roleId);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(roleId, result.RoleId);
        }

        [Fact]
        public async Task GetRoleById_InvalidId_ReturnsNull()
        {
            // Arrange
            var roleId = "INVALID";
            _mockRepository.Setup(r => r.GetRoleById(roleId)).ReturnsAsync((Role?)null);

            // Act
            var result = await _service.GetRoleById(roleId);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task AddRole_ValidRole_ReturnsRole()
        {
            // Arrange
            var role = new Role { RoleId = "R003", RoleName = "Developer" };
            _mockRepository.Setup(r => r.AddRole(role)).ReturnsAsync(role);

            // Act
            var result = await _service.AddRole(role);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Developer", result.RoleName);
        }

        [Fact]
        public async Task UpdateRole_ValidInput_ReturnsUpdatedRole()
        {
            // Arrange
            var roleId = "R001";
            var updatedRole = new Role { RoleId = roleId, RoleName = "Updated Admin" };
            _mockRepository.Setup(r => r.UpdateRole(roleId, updatedRole)).ReturnsAsync(updatedRole);

            // Act
            var result = await _service.UpdateRole(roleId, updatedRole);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Updated Admin", result.RoleName);
        }

        [Fact]
        public async Task DeleteRole_ValidId_ReturnsTrue()
        {
            // Arrange
            var roleId = "R001";
            _mockRepository.Setup(r => r.DeleteRole(roleId)).ReturnsAsync(true);

            // Act
            var result = await _service.DeleteRole(roleId);

            // Assert
            Assert.True(result);
        }

        [Fact]
        public async Task DeleteRole_InvalidId_ReturnsFalse()
        {
            // Arrange
            var roleId = "INVALID";
            _mockRepository.Setup(r => r.DeleteRole(roleId)).ReturnsAsync(false);

            // Act
            var result = await _service.DeleteRole(roleId);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public async Task DeleteRole_EmptyId_ReturnsFalse()
        {
            // Arrange
            var roleId = string.Empty;

            // Act
            var result = await _service.DeleteRole(roleId);

            // Assert
            Assert.False(result);
        }
    }
}
