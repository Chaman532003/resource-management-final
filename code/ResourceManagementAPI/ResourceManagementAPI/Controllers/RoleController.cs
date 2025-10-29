using Microsoft.AspNetCore.Mvc;
using ResourceManagement.Business_logic_layer.Interfaces;
using ResourceManagement.Data_Access_Layer.DTOs;
using ResourceManagement.Data_Access_Layer.Models;
using AutoMapper;

namespace ResourceManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RoleController : ControllerBase
    {
        private readonly IRoleService _roleService;
        private readonly IMapper _mapper;

        public RoleController(IRoleService roleService, IMapper mapper)
        {
            _roleService = roleService;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllRoles()
        {
            var roles = await _roleService.GetAllRoles();
            var dtoList = _mapper.Map<IEnumerable<RoleDTO>>(roles);
            return Ok(dtoList);
        }

        [HttpGet("role-by-id")]
        public async Task<IActionResult> GetRoleById(GenericArgument arg)
        {
            var role = await _roleService.GetRoleById(arg.argument);
            var dto = _mapper.Map<RoleDTO>(role);
            return Ok(dto);
        }

        [HttpPost]
        public async Task<IActionResult> AddRole(RoleDTO roleDto)
        {
            var role = _mapper.Map<Role>(roleDto);
            var added = await _roleService.AddRole(role);
            var dto = _mapper.Map<RoleDTO>(added);
            return Ok(dto);
        }

        [HttpPut("role")]
        public async Task<IActionResult> UpdateRole(GenericArgument arg, RoleDTO roleDto)
        {
            var role = _mapper.Map<Role>(roleDto);
            var updated = await _roleService.UpdateRole(role);
            var dto = _mapper.Map<RoleDTO>(updated);
            return Ok(dto);
        }

        [HttpDelete("role")]
        public async Task<IActionResult> DeleteRole(GenericArgument arg)
        {
            var deleted = await _roleService.DeleteRole(arg.argument);
            return Ok(deleted);
        }
    }
}
