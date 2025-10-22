using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ResourceManagement.Business_logic_layer.Interfaces;
using ResourceManagement.Data_Access_Layer.DTOs;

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
            return Ok(holidays);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetHolidayById(string id)
        {
            var holiday = await _service.GetHolidayByIdAsync(id);
            if (holiday == null) return NotFound();
            return Ok(holiday);
        }

        [HttpPost]
        public async Task<IActionResult> AddHoliday([FromBody] HolidayDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var result = await _service.AddHolidayAsync(dto);
            return result ? Ok() : BadRequest();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateHoliday(string id, [FromBody] HolidayDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var result = await _service.UpdateHolidayAsync(id, dto);
            return result ? Ok() : NotFound();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteHoliday(string id)
        {
            var result = await _service.DeleteHolidayAsync(id);
            return result ? Ok() : NotFound();
        }
    }
}
