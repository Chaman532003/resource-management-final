using Microsoft.AspNetCore.Mvc;
using ResourceManagement.Business_Logic_Layer.Services.Interfaces;
using ResourceManagement.Data_Access_Layer.DTOs;
using ResourceManagement.Data_Access_Layer.Validation;
using System.ComponentModel.DataAnnotations;

namespace ResourceManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InternPerformanceController : ControllerBase
    {
        private readonly IInternPerformanceService _service;

        public InternPerformanceController(IInternPerformanceService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllPerformances(
            [ColumnValidator(typeof(InternPerformanceDTO))] string? sortColumn = "TechnicalScore",
            [RegularExpression("ASC|DESC")] string? sortOrder = "ASC")
        {
            var result = await _service.GetAllPerformancesAsync(sortColumn!, sortOrder!);
            return Ok(result);
        }

        [HttpGet("InternPerformance")]
        public async Task<IActionResult> GetPerformanceById(GenericArgument arg)
        {
            var result = await _service.GetPerformanceByIdAsync(arg.argument);
            if (result == null) return NotFound();
            return Ok(result);
        }

        [HttpGet("intern")]
        public async Task<IActionResult> GetPerformancesByInternId(GenericArgument arg)
        {
            var result = await _service.GetPerformancesByInternIdAsync(arg.argument);
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> CreatePerformance([FromBody] InternPerformanceDTO dto)
        {
            var result = await _service.CreatePerformanceAsync(dto);
            return CreatedAtAction(nameof(GetPerformanceById), new { id = result.PerfId }, result);
        }

        [HttpPut("InternPerformance")]
        public async Task<IActionResult> UpdatePerformance([FromBody] InternPerformanceDTO dto)
        {
            var result = await _service.UpdatePerformanceAsync(dto);
            if (result == null) return NotFound();
            return Ok(result);
        }

        [HttpDelete("InternPerformance")]
        public async Task<IActionResult> DeletePerformance(GenericArgument arg)
        {
            var result = await _service.DeletePerformanceAsync(arg.argument);
            if (result != null) return Ok(result);
            return NoContent();
        }
    }
}
