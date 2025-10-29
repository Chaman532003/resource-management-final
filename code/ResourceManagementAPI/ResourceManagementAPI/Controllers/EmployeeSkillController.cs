using Microsoft.AspNetCore.Mvc;
using ResourceManagement.Business_logic_layer.Interfaces;
using ResourceManagement.Data_Access_Layer.DTOs;
using ResourceManagement.Data_Access_Layer.Models;
using AutoMapper;

namespace ResourceManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeSkillController : ControllerBase
    {
        private readonly IEmployeeSkillService _employeeSkillService;
        private readonly IMapper _mapper;

        public EmployeeSkillController(IEmployeeSkillService employeeSkillService, IMapper mapper)
        {
            _employeeSkillService = employeeSkillService;
            _mapper = mapper;
        }

        // GET: api/EmployeeSkill
        [HttpGet]
        public async Task<IActionResult> GetAllEmployeeSkills()
        {
            var empSkills = await _employeeSkillService.GetAllEmployeeSkills();
            var dtoList = _mapper.Map<IEnumerable<EmployeeSkillDto>>(empSkills);
            return Ok(dtoList);
        }

        // GET: api/EmployeeSkill/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetEmployeeSkillById(GenericArgument arg)
        {
            var empSkill = await _employeeSkillService.GetEmployeeSkillById(arg.argument);
            if (empSkill == null)
                return NotFound($"EmployeeSkill with ID {arg.argument} not found.");

            var dto = _mapper.Map<EmployeeSkillDto>(empSkill);
            return Ok(dto);
        }

        // POST: api/EmployeeSkill
        [HttpPost]
        public async Task<IActionResult> AddEmployeeSkill(EmployeeSkillDto employeeSkillDto)
        {
            if (employeeSkillDto == null)
                return BadRequest("Invalid EmployeeSkill data.");

            var empSkill = _mapper.Map<EmployeeSkill>(employeeSkillDto);
            var added = await _employeeSkillService.AddEmployeeSkill(empSkill);
            var dto = _mapper.Map<EmployeeSkillDto>(added);

            return CreatedAtAction(nameof(GetEmployeeSkillById), new { id = dto.EmpSkillId }, dto);
        }

        // PUT: api/EmployeeSkill/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateEmployeeSkill(GenericArgument arg, EmployeeSkillDto employeeSkillDto)
        {
            if (employeeSkillDto == null || arg.argument != employeeSkillDto.EmpSkillId)
                return BadRequest("EmployeeSkill ID mismatch.");

            var empSkill = _mapper.Map<EmployeeSkill>(employeeSkillDto);
            var updated = await _employeeSkillService.UpdateEmployeeSkill(empSkill);

            if (updated == null)
                return NotFound($"EmployeeSkill with ID {arg.argument} not found.");

            var dto = _mapper.Map<EmployeeSkillDto>(updated);
            return Ok(dto);
        }

        // DELETE: api/EmployeeSkill/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEmployeeSkill(GenericArgument arg)
        {
            var deleted = await _employeeSkillService.DeleteEmployeeSkill(arg.argument);
            if (!deleted)
                return NotFound($"EmployeeSkill with ID {arg.argument} not found.");

            return Ok($"EmployeeSkill with ID {arg.argument} deleted successfully.");
        }
    }
}
