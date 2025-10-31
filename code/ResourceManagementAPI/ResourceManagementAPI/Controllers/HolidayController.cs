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

        public HolidayController(IHolidayService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllHolidays()
        {
            var holidays = await _service.GetAllHolidaysAsync();
            return Ok(holidays);
        }

        [HttpPost("get-by-id")]
        public async Task<IActionResult> GetHolidayByHolidayId([FromBody] GenericArgument request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.argument))
                return BadRequest("HolidayId is required.");

            var holiday = await _service.GetHolidayByHolidayIdAsync(request.argument);
            if (holiday == null)
                return NotFound($"Holiday with ID '{request.argument}' not found.");

            return Ok(holiday);
        }

        [HttpPost("add")]
        public async Task<IActionResult> AddHoliday([FromBody] HolidayDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

           
            var result = await _service.AddHolidayAsync(dto);
            return result ? Ok("Holiday added successfully.") : BadRequest("Failed to add holiday.");
        }

        [HttpPut("update")]
        public async Task<IActionResult> UpdateHolidayByHolidayId([FromBody] HolidayDto dto)
        {
            if (dto == null || string.IsNullOrWhiteSpace(dto.HolidayId))
                return BadRequest("HolidayId is required.");

            var result = await _service.UpdateHolidayByHolidayIdAsync(dto);
            return result ? Ok("Holiday updated successfully.") : BadRequest("Failed to update holiday.");
        }

        [HttpDelete("delete")]
        public async Task<IActionResult> DeleteHolidayByHolidayId([FromBody] GenericArgument request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.argument))
                return BadRequest("HolidayId is required.");

            var result = await _service.DeleteHolidayByHolidayIdAsync(request.argument);
            return result ? Ok("Holiday deleted successfully.") : NotFound($"Holiday with ID '{request.argument}' not found.");
        }
    }
}
