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
        public async Task<IActionResult> GetAll(
            [ColumnValidator(typeof(InternPerformance))] string? sortColumn = "TechnicalScore",
            [RegularExpression("ASC|DESC")] string? sortOrder = "ASC")
        {
            var list = await _service.GetAllAsync(sortColumn!, sortOrder!);
            var dtos = _mapper.Map<IEnumerable<InternPerformanceDTO>>(list);
            return Ok(dtos);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(string id)
        {
            var entity = await _service.GetByIdAsync(id);
            if (entity == null) return NotFound();
            return Ok(_mapper.Map<InternPerformanceDTO>(entity));
        }

        [HttpGet("intern/{internId}")]
        public async Task<IActionResult> GetByInternId(string internId)
        {
            var list = await _service.GetByInternIdAsync(internId);
            var dtos = _mapper.Map<IEnumerable<InternPerformanceDTO>>(list);
            return Ok(dtos);
        }

        [HttpPost]
        public async Task<IActionResult> Add([FromBody] InternPerformanceDTO dto)
        {
            var entity = _mapper.Map<InternPerformance>(dto);
            var created = await _service.AddAsync(entity);
            return CreatedAtAction(nameof(GetById), new { id = created.PerfId }, _mapper.Map<InternPerformanceDTO>(created));
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(string id, [FromBody] InternPerformanceDTO dto)
        {
            var entity = _mapper.Map<InternPerformance>(dto);
            var updated = await _service.UpdateAsync(id, entity);
            if (updated == null) return NotFound();
            return Ok(_mapper.Map<InternPerformanceDTO>(updated));
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            var entity = await _service.DeleteAsync(id);
            if (entity != null) return Ok(_mapper.Map<InternPerformanceDTO>(entity));
            return NoContent();
        }
    }
}
