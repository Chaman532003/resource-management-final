using Microsoft.AspNetCore.Mvc;
using ResourceManagement.Business_logic_layer.Interfaces;
using ResourceManagement.Data_Access_Layer.DTOs;
using System.Threading.Tasks;


namespace ResourceManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TimeSheetController : ControllerBase
    {
        private readonly ITimeSheetService _service;

        public TimeSheetController(ITimeSheetService service)
        {
            _service = service;
        }

        [HttpGet("get-all")]
        public async Task<IActionResult> GetAllTimeSheetAsync()
        {

            var timesheets = await _service.GetAllTimeSheetAsync();
            return Ok(timesheets);

        }

        [HttpGet("get-by-id")]
        public async Task<IActionResult> GetTimesheetByTimesheetIdAsync([FromBody] TimesheetRequest request)
        {
            if (request == null || string.IsNullOrEmpty(request.TimesheetId))
                return BadRequest("TimesheetId is required.");


            var result = await _service.GetTimesheetByTimesheetIdAsync(request);

            if (result == null)
                return NotFound("Timesheet not found.");

            return Ok(result);

        }

        [HttpPost("add")]
        public async Task<IActionResult> AddTimesheetAsync([FromBody] TimeSheetDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var success = await _service.AddTimeSheetAsync(dto);

            return success ? Ok("Timesheet added successfully.") : BadRequest("Failed to add timesheet.");
        }

        [HttpPut("update")]
        public async Task<IActionResult> UpdateTimeSheetByTimesheetIdAsync([FromBody] TimeSheetDto dto)
        {
            if (dto == null || string.IsNullOrEmpty(dto.TimesheetId))
                return BadRequest("TimesheetId is required.");

            var success = await _service.UpdateTimeSheetByTimesheetIdAsync(dto);

            return success ? Ok("Timesheet updated successfully.") : BadRequest("Failed to update timesheet.");
        }

        [HttpDelete("delete")]
        public async Task<IActionResult> DeleteTimeSheetByTimesheetIdAsync([FromBody] TimesheetRequest request)
        {
            if (request == null || string.IsNullOrEmpty(request.TimesheetId))
                return BadRequest("TimesheetId is required.");

            var success = await _service.DeleteTimeSheetByTimesheetIdAsync(request);


            return success ? Ok("Timesheet deleted successfully.") : NotFound("Timesheet not found.");
        }
    }
}
