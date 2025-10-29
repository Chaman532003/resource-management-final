using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ResourceManagement.Business_Logic_Layer.Services.Interfaces;
using ResourceManagement.Data_Access_Layer.DTOs;
using ResourceManagement.Data_Access_Layer.Models;
using AutoMapper;
using System.ComponentModel.DataAnnotations;
using ResourceManagement.Data_Access_Layer.Validation;

namespace ResourceManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InternPerformanceController : ControllerBase
    {
        private readonly IInternPerformanceService _service;
        private readonly IMapper _mapper;

        public InternPerformanceController(IInternPerformanceService service, IMapper mapper)
        {
            _service = service;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllPerformances(
            [ColumnValidator(typeof(InternPerformance))] string? sortColumn = "TechnicalScore",
            [RegularExpression("ASC|DESC")] string? sortOrder = "ASC")
        {
            var list = await _service.GetAllPerformancesAsync(sortColumn!, sortOrder!);
            var dtos = _mapper.Map<IEnumerable<InternPerformanceDTO>>(list);
            return Ok(dtos);
        }

        [HttpGet("InternPerformance")]
        public async Task<IActionResult> GetPerformanceById(GenericArgument arg)
        {
            var entity = await _service.GetPerformanceByIdAsync(arg.argument);
            if (entity == null) return NotFound();
            return Ok(_mapper.Map<InternPerformanceDTO>(entity));
        }

        [HttpGet("intern")]
        public async Task<IActionResult> GetPerformancesByInternId(GenericArgument arg)
        {
            var list = await _service.GetPerformancesByInternIdAsync(arg.argument);
            var dtos = _mapper.Map<IEnumerable<InternPerformanceDTO>>(list);
            return Ok(dtos);
        }

        [HttpPost]
        public async Task<IActionResult> CreatePerformance([FromBody] InternPerformanceDTO dto)
        {
            var entity = _mapper.Map<InternPerformance>(dto);
            var created = await _service.CreatePerformanceAsync(entity);
            return CreatedAtAction(nameof(GetPerformanceById), new { id = created.PerfId }, _mapper.Map<InternPerformanceDTO>(created));
        }

        [HttpPut("InternPerformance")]
        public async Task<IActionResult> UpdatePerformance([FromBody] InternPerformanceDTO dto)
        {
            var entity = _mapper.Map<InternPerformance>(dto);
            var updated = await _service.UpdatePerformanceAsync(entity);
            if (updated == null) return NotFound();
            return Ok(_mapper.Map<InternPerformanceDTO>(updated));
        }

        [HttpDelete("InternPerformance")]
        public async Task<IActionResult> DeletePerformance(GenericArgument arg)
        {
            var entity = await _service.DeletePerformanceAsync(arg.argument);
            if (entity != null) return Ok(_mapper.Map<InternPerformanceDTO>(entity));
            return NoContent();
        }
    }
}
