using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using ResourceManagement.Business_logic_layer.Interfaces;
using ResourceManagement.Data_Access_Layer.DTOs;
using ResourceManagement.Data_Access_Layer.Models;

namespace ResourceManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HolidayController : ControllerBase
    {
        private readonly IHolidayService _service;
        private readonly IMapper _mapper;

        public HolidayController(IHolidayService service, IMapper mapper)
        {
            _service = service;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllHolidays()
        {
            var holidays = await _service.GetAllHolidaysAsync();
            var dtoList = _mapper.Map<IEnumerable<HolidayDto>>(holidays);
            return Ok(dtoList);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetHolidayById(GenericArgument arg)
        {
            var holiday = await _service.GetHolidayAsync(arg.argument);
            if (holiday == null) return NotFound();

            var dto = _mapper.Map<HolidayDto>(holiday);
            return Ok(dto);
        }

        [HttpPost]
        public async Task<IActionResult> AddHoliday([FromBody] HolidayDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var holiday = _mapper.Map<Holiday>(dto);
            var result = await _service.AddHolidayAsync(holiday);

            return result ? Ok("Holiday added successfully") : BadRequest("Failed to add holiday");
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateHoliday([FromBody] HolidayDto dto)
        {
            var existing = await _service.GetHolidayAsync(dto.HolidayId);
            if (existing == null) return NotFound();

            _mapper.Map(dto, existing);
            var result = await _service.UpdateHolidayAsync(existing);

            return result ? Ok("Updated successfully") : BadRequest("Update failed");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteHoliday(GenericArgument arg)
        {
            var result = await _service.DeleteHolidayAsync(arg.argument);
            return result ? Ok("Deleted successfully") : NotFound("Holiday not found");
        }
    }
}
