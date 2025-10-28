using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ResourceManagement.Business_logic_layer.Interfaces;
using ResourceManagement.Data_Access_Layer.DTOs;
using ResourceManagement.Data_Access_Layer.Models;

namespace ResourceManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TimeSheetController : ControllerBase
    {
        private readonly ITimeSheetService _service;
        private readonly IMapper _mapper;

        public TimeSheetController(ITimeSheetService service, IMapper mapper)
        {
            _service = service;
            _mapper = mapper;
        }

        [HttpGet("get-all")]
        public async Task<IActionResult> GetAllTimeSheetAsync()
        {
            var timesheets = await _service.GetAllTimeSheetAsync();
            var dtoList = _mapper.Map<IEnumerable<TimeSheetDto>>(timesheets);
            return Ok(dtoList);
        }

        [HttpGet("get-by-id")]
        public async Task<IActionResult> GetTimesheetByTimesheetIdAsync([FromBody] TimeSheetDto dto)
        {
            if (dto == null || string.IsNullOrEmpty(dto.TimesheetId))
                return BadRequest("TimesheetId is required.");

            var timesheet = _mapper.Map<Timesheet>(dto);
            var result = await _service.GetTimesheetByTimesheetIdAsync(timesheet);

            if (result == null)
                return NotFound("Timesheet not found.");

            return Ok(_mapper.Map<TimeSheetDto>(result));
        }

        [HttpPost("add")]
        public async Task<IActionResult> AddAsync([FromBody] TimeSheetDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var entity = _mapper.Map<Timesheet>(dto);
            var success = await _service.AddAsync(entity);

            return success ? Ok("Timesheet added successfully.") : BadRequest("Failed to add timesheet.");
        }

        [HttpPut("update")]
        public async Task<IActionResult> UpdateTimeSheetByTimesheetIdAsync([FromBody] TimeSheetDto dto)
        {
            if (dto == null || string.IsNullOrEmpty(dto.TimesheetId))
                return BadRequest("TimesheetId is required.");

            var existing = await _service.GetTimesheetByTimesheetIdAsync(_mapper.Map<Timesheet>(dto));
            if (existing == null)
                return NotFound("Timesheet not found.");

            _mapper.Map(dto, existing);
            var success = await _service.UpdateTimeSheetByTimesheetIdAsync(existing);

            return success ? Ok("Timesheet updated successfully.") : BadRequest("Failed to update timesheet.");
        }

        [HttpDelete("delete")]
        public async Task<IActionResult> DeleteTimeSheetByTimesheetIdAsync([FromBody] TimeSheetDto dto)
        {
            if (dto == null || string.IsNullOrEmpty(dto.TimesheetId))
                return BadRequest("TimesheetId is required.");

            var entity = _mapper.Map<Timesheet>(dto);
            var success = await _service.DeleteTimeSheetByTimesheetIdAsync(entity);

            return success ? Ok("Timesheet deleted successfully.") : NotFound("Timesheet not found.");
        }
    }
}
