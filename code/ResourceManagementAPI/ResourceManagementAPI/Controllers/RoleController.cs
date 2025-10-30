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

            var roles = await _roleService.GetAllRoles();

            return Ok(roles);
        }

        [HttpGet("get-by-id")]
        public async Task<IActionResult> GetRoleById([FromBody] GenericArgument argument)
        {

            var role = await _roleService.GetRoleById(argument);

            if (string.IsNullOrEmpty(argument.argument))
                return BadRequest("Role ID is required.");

          
            return Ok(role);
        }

        [HttpPost("add")]
        public async Task<IActionResult> AddRole([FromBody] RoleDTO dto)
        {


            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var added = await _roleService.AddRole(dto);

            return Ok(added);
        }

        [HttpPut("update")]
        public async Task<IActionResult> UpdateRole([FromBody] RoleDTO dto)
        {

            if (dto == null || string.IsNullOrEmpty(dto.RoleId))
                return BadRequest("Role ID is required.");

            var updated = await _roleService.UpdateRole(dto);
            return updated == null ? NotFound("Role not found.") : Ok(updated);

        }

        [HttpDelete("delete")]
        public async Task<IActionResult> DeleteRole([FromBody] GenericArgument argument)
        {
            if (string.IsNullOrEmpty(argument.argument))
                return BadRequest("Role ID is required.");

            var deleted = await _roleService.DeleteRole(argument);
            return deleted ? Ok("Role deleted successfully.") : NotFound("Role not found.");
        }
    }
}
