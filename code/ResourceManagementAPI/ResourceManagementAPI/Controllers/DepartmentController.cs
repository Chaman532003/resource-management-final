using Microsoft.AspNetCore.Mvc;
using ResourceManagement.Business_logic_layer.Interfaces;
using ResourceManagement.Data_Access_Layer.DTOs;

namespace ResourceManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentController : ControllerBase
    {
        private readonly IDepartmentService _departmentService;

        public DepartmentController(IDepartmentService departmentService)
        {
            _departmentService = departmentService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllDepartments()
        {
            var dtoList = await _departmentService.GetAllDepartments();
            return Ok(dtoList);
        }

        [HttpGet("department")]
        public async Task<IActionResult> GetDepartmentById([FromBody] GenericArgument arg)
        {
            if (arg == null || string.IsNullOrEmpty(arg.argument))
                return BadRequest("Department ID is required.");

            var dto = await _departmentService.GetDepartmentById(arg.argument);
            if (dto == null)
                return NotFound("Department not found.");

            return Ok(dto);
        }

        [HttpPost]
        public async Task<IActionResult> AddDepartment([FromBody] DepartmentDTO departmentDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var dto = await _departmentService.AddDepartment(departmentDto);
            return Ok(dto);
        }

        [HttpPut("department")]
        public async Task<IActionResult> UpdateDepartment([FromBody] DepartmentDTO departmentDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var dto = await _departmentService.UpdateDepartment(departmentDto);
            return Ok(dto);
        }

        [HttpDelete("department")]
        public async Task<IActionResult> DeleteDepartment([FromBody] GenericArgument arg)
        {
            if (arg == null || string.IsNullOrEmpty(arg.argument))
                return BadRequest("Department ID is required.");

            var deleted = await _departmentService.DeleteDepartment(arg.argument);
            return deleted ? Ok("Department deleted successfully.") : NotFound("Department not found.");
        }
    }
}
