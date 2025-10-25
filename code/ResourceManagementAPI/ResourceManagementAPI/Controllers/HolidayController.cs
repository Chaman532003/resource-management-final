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

        [HttpPost("get-by-id")]
        public async Task<IActionResult> GetHolidayById([FromBody] HolidayRequest request)
        {
            if (request == null || string.IsNullOrEmpty(request.HolidayId))
                return BadRequest("HolidayId is required.");

            var holiday = await _service.GetHolidayByIdAsync(request);
            if (holiday == null)
                return NotFound("Holiday not found.");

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

        
        [HttpPost("update")]
        public async Task<IActionResult> UpdateHoliday([FromBody] HolidayDto dto)
        {
            if (dto == null || string.IsNullOrEmpty(dto.HolidayId))
                return BadRequest("HolidayId is required.");

            // Wrap DTO ID in a HolidayRequest to pass to service
            var request = new HolidayRequest { HolidayId = dto.HolidayId };

            var existing = await _service.GetHolidayByIdAsync(request);
            if (existing == null)
                return NotFound("Holiday not found.");

            _mapper.Map(dto, existing);

            var result = await _service.UpdateHolidayAsync(existing);

            return result
                ? Ok("Holiday updated successfully.")
                : BadRequest("Failed to update holiday.");
        }


        [HttpDelete("delete")]
        public async Task<IActionResult> DeleteHoliday([FromBody] HolidayRequest request)
        {
            if (request == null || string.IsNullOrEmpty(request.HolidayId))
                return BadRequest("HolidayId is required.");

            var result = await _service.DeleteHolidayAsync(request);

            return result
                ? Ok("Holiday deleted successfully.")
                : NotFound("Holiday not found.");
        }
    }
}
