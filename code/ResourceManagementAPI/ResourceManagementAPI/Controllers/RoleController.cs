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

        [HttpGet]
        public async Task<IActionResult> GetAllRoles()
        {
            var roles = await _roleService.GetAllRoles();
            return Ok(roles);
        }

        [HttpGet("role-by-id")]
        public async Task<IActionResult> GetRoleById(GenericArgument arg)
        {
            var role = await _roleService.GetRoleById(arg.argument);
            return Ok(role);
        }

        [HttpPost]
        public async Task<IActionResult> AddRole(RoleDTO roleDto)
        {
            var added = await _roleService.AddRole(roleDto);
            return Ok(added);
        }

        [HttpPut("role")]
        public async Task<IActionResult> UpdateRole(GenericArgument arg, RoleDTO roleDto)
        {
            var updated = await _roleService.UpdateRole(roleDto);
            return Ok(updated);
        }

        [HttpDelete("role")]
        public async Task<IActionResult> DeleteRole(GenericArgument arg)
        {
            var deleted = await _roleService.DeleteRole(arg.argument);
            return Ok(deleted);
        }
    }
}
