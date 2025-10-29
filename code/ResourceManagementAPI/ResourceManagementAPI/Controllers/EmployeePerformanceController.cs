using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using ResourceManagement.Business_logic_layer.Interfaces;
using ResourceManagement.Data_Access_Layer.DTOs;
using ResourceManagement.Data_Access_Layer.Models;

namespace ResourceManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeePerformanceController : ControllerBase
    {
        private readonly IEmployeePerformanceService _service;
        private readonly IMapper _mapper;

        public EmployeePerformanceController(IEmployeePerformanceService service, IMapper mapper)
        {
            _service = service;
            _mapper = mapper;
        }

        [HttpGet("get-all")]
        public async Task<IActionResult> GetAllPerformances()
        {
            var performances = await _service.GetAllEmployeePerformancesAsync();
            var dtoList = _mapper.Map<IEnumerable<EmployeePerformanceDto>>(performances);
            return Ok(dtoList);
        }

        [HttpGet("get-by-id")]
        public async Task<IActionResult> GetPerformanceById([FromBody] EmployeePerformanceRequest request)
        {
            if (request == null || string.IsNullOrEmpty(request.EmpPerfId))
                return BadRequest("EmpPerfId is required.");

            var performance = await _service.GetEmployeePerformanceByPerformanceIdAsync(request);
            if (performance == null)
                return NotFound("Performance record not found.");

            var dto = _mapper.Map<EmployeePerformanceDto>(performance);
            return Ok(dto);
        }

        [HttpPost("add")]
        public async Task<IActionResult> AddEmployeePerformance([FromBody] EmployeePerformanceDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var entity = _mapper.Map<EmployeePerformance>(dto);
            var result = await _service.AddEmployeePerformanceAsync(entity);

            if (!result)
                return BadRequest("Failed to add performance.");

            return CreatedAtAction(nameof(GetPerformanceById), new { id = entity.EmpPerfId }, dto);
        }


        [HttpPut("update")]
        public async Task<IActionResult> UpdatePerformance([FromBody] EmployeePerformanceDto dto)
        {
            if (dto == null || string.IsNullOrEmpty(dto.EmpPerfId))
                return BadRequest("EmpPerfId is required.");

            var existing = await _service.GetEmployeePerformanceByPerformanceIdAsync(new EmployeePerformanceRequest { EmpPerfId = dto.EmpPerfId });
            if (existing == null)
                return NotFound("Performance record not found.");

            _mapper.Map(dto, existing);
            var result = await _service.UpdateEmployeePerformanceByPerformanceIdAsync(existing);

            if (!result)
                return BadRequest("Failed to update performance.");

            return Ok("Performance updated successfully.");
        }

        [HttpDelete("delete")]
        public async Task<IActionResult> DeletePerformance([FromBody] EmployeePerformanceRequest request)
        {
            if (request == null || string.IsNullOrEmpty(request.EmpPerfId))
                return BadRequest("EmpPerfId is required.");

            var result = await _service.DeleteEmployeePerformanceByPerformanceIdAsync(request);

            if (!result)
                return NotFound("Performance record not found.");

            return Ok("Performance deleted successfully.");
        }
    }
}
