using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using ResourceManagement.Business_logic_layer.Interfaces;
using ResourceManagement.Data_Access_Layer.DTOs;
using ResourceManagement.Data_Access_Layer.Models;

namespace ResourceManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeePerformanceController : ControllerBase
    {
        private readonly IEmployeePerformanceService _service;
        private readonly IMapper _mapper;

        public EmployeePerformanceController(IEmployeePerformanceService service, IMapper mapper)
        {
            _service = service;
            _mapper = mapper;
        }

        [HttpGet("all")]
        public async Task<IActionResult> GetAllPerformances()
        {
            var performances = await _service.GetAllEmployeePerformancesAsync();
            var dtoList = _mapper.Map<IEnumerable<EmployeePerformanceDto>>(performances);
            return Ok(dtoList);
        }

        [HttpGet("get")]
        public async Task<IActionResult> GetPerformanceById([FromBody] EmployeePerformanceRequest dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var performance = await _service.GetEmployeePerformanceByPerformanceIdAsync(dto);
            if (performance == null)
                return NotFound();

            var mapped = _mapper.Map<EmployeePerformanceDto>(performance);
            return Ok(mapped);
        }

        [HttpPost("add")]
        public async Task<IActionResult> AddPerformance([FromBody] EmployeePerformanceDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _service.AddEmployeePerformanceAsync(dto);
            if (result==null)
                return BadRequest();

            return CreatedAtAction(nameof(GetPerformanceById), new { id = dto.EmpPerfId }, dto);
        }

        [HttpPut("update")]
        public async Task<IActionResult> UpdatePerformance([FromBody] EmployeePerformanceDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (dto == null)
                return NotFound();
            var result = await _service.UpdateEmployeePerformanceByPerformanceIdAsync(dto);
            return result ? Ok() : BadRequest();
        }

        [HttpDelete("delete")]
        public async Task<IActionResult> DeletePerformance([FromBody] EmployeePerformanceRequest dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _service.DeleteEmployeePerformanceByPerformanceIdAsync(dto);
            return result ? NoContent() : NotFound();
        }
    }
}
