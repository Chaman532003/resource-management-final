using Microsoft.AspNetCore.Mvc;
using ResourceManagement.Business_logic_layer.Interfaces;
using ResourceManagement.Data_Access_Layer.DTOs;

namespace ResourceManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LeaveRequestController : ControllerBase
    {
        private readonly ILeaveRequestService _leaveRequestService;

        public LeaveRequestController(ILeaveRequestService leaveRequestService)
        {
            _leaveRequestService = leaveRequestService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllLeaveRequests()
        {
            var result = await _leaveRequestService.GetAllLeaveRequests();
            return Ok(result);
        }

        [HttpPost("by-id")]
        public async Task<IActionResult> GetLeaveRequestById([FromBody] LeaveRequestIdDto request)
        {
            var result = await _leaveRequestService.GetLeaveRequestById(request.Id);
            if (result == null) return NotFound();
            return Ok(result);
        }

        [HttpPost("by-employee")]
        public async Task<IActionResult> GetLeaveRequestsByEmployeeId([FromBody] EmployeeIdDto request)
        {
            var result = await _leaveRequestService.GetLeaveRequestsByEmployeeId(request.EmpId);
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> AddLeaveRequest(LeaveRequestDto leaveRequestDto)
        {
            var result = await _leaveRequestService.AddLeaveRequest(leaveRequestDto);
            return Ok(result);
        }

        [HttpPut]
        public async Task<IActionResult> UpdateLeaveRequest(LeaveRequestDto leaveRequestDto)
        {
            var result = await _leaveRequestService.UpdateLeaveRequest(leaveRequestDto);
            return Ok(result);
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteLeaveRequest([FromBody] LeaveRequestIdDto request)
        {
            var deleted = await _leaveRequestService.DeleteLeaveRequest(request.Id);
            return Ok(deleted);
        }
    }
}
