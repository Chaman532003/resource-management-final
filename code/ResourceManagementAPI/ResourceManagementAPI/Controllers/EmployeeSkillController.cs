using Microsoft.AspNetCore.Mvc;
using ResourceManagement.Business_logic_layer.Interfaces;
using ResourceManagement.Data_Access_Layer.DTOs;

namespace ResourceManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeSkillController : ControllerBase
    {
        private readonly IEmployeeSkillService _employeeSkillService;

        public EmployeeSkillController(IEmployeeSkillService employeeSkillService)
        {
            _employeeSkillService = employeeSkillService;
        }

        // GET: api/EmployeeSkill
        [HttpGet]
        public async Task<IActionResult> GetAllEmployeeSkills()
        {
            var employeeSkills = await _employeeSkillService.GetAllEmployeeSkills();
            return Ok(employeeSkills);
        }

        // GET: api/EmployeeSkill/{id}
        [HttpGet("EmpSkill")]
        public async Task<IActionResult> GetEmployeeSkillById(GenericArgument arg)
        {
            var employeeSkill = await _employeeSkillService.GetEmployeeSkillById(arg.argument);

            if (employeeSkill == null)
                return NotFound($"Employee skill with ID {arg.argument} not found.");

            return Ok(employeeSkill);
        }

        // POST: api/EmployeeSkill
        [HttpPost]
        public async Task<IActionResult> AddEmployeeSkill(EmployeeSkillDto employeeSkillDto)
        {
            if (employeeSkillDto == null)
                return BadRequest("Invalid employee skill data.");

            var addedSkill = await _employeeSkillService.AddEmployeeSkill(employeeSkillDto);
            return CreatedAtAction(nameof(GetEmployeeSkillById), new { id = addedSkill.EmpSkillId }, addedSkill);
        }

        // PUT: api/EmployeeSkill
        [HttpPut("EmpSkill")]
        public async Task<IActionResult> UpdateEmployeeSkill(EmployeeSkillDto employeeSkillDto)
        {
            if (employeeSkillDto == null)
                return BadRequest("Invalid employee skill data.");

            var updatedSkill = await _employeeSkillService.UpdateEmployeeSkill(employeeSkillDto);

            if (updatedSkill == null)
                return NotFound($"Employee skill with ID {employeeSkillDto.EmpSkillId} not found.");

            return Ok(updatedSkill);
        }

        // DELETE: api/EmployeeSkill/{id}
        [HttpDelete("EmpSkill")]
        public async Task<IActionResult> DeleteEmployeeSkill(GenericArgument arg)
        {
            var deleted = await _employeeSkillService.DeleteEmployeeSkill(arg.argument);

            if (!deleted)
                return NotFound($"Employee skill with ID {arg.argument} not found.");

            return Ok($"Employee skill with ID {arg.argument} deleted successfully.");
        }
    }
}
