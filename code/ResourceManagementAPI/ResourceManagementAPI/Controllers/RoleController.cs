using Microsoft.AspNetCore.Mvc;
using ResourceManagement.Business_logic_layer.Interfaces;
using ResourceManagement.Data_Access_Layer.DTOs;

namespace ResourceManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RoleController : ControllerBase
    {
        private readonly IRoleService _roleService;

        public RoleController(IRoleService roleService)
        {
            _roleService = roleService;
        }

        [HttpGet("get-all")]
        public async Task<IActionResult> GetAllRoles()
        {
            var roles = await _roleService.GetAllRolesAsync();
            return Ok(roles);
        }

        [HttpGet("get-by-id")]
        public async Task<IActionResult> GetRoleById([FromBody] string id)
        {
            if (string.IsNullOrEmpty(id))
                return BadRequest("Role ID is required.");

            var role = await _roleService.GetRoleByIdAsync(id);
            if (role == null)
                return NotFound("Role not found.");

            return Ok(role);
        }

        [HttpPost("add")]
        public async Task<IActionResult> AddRole([FromBody] RoleDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var added = await _roleService.AddRoleAsync(dto);
            return Ok(added);
        }

        [HttpPut("update")]
        public async Task<IActionResult> UpdateRole([FromBody] RoleDTO dto)
        {
            if (dto == null || string.IsNullOrEmpty(dto.RoleId))
                return BadRequest("Role ID is required.");

            var updated = await _roleService.UpdateRoleAsync(dto);
            return updated == null ? NotFound("Role not found.") : Ok(updated);
        }

        [HttpDelete("delete")]
        public async Task<IActionResult> DeleteRole([FromBody] string id)
        {
            if (string.IsNullOrEmpty(id))
                return BadRequest("Role ID is required.");

            var deleted = await _roleService.DeleteRoleAsync(id);
            return deleted ? Ok("Role deleted successfully.") : NotFound("Role not found.");
        }
    }
}
