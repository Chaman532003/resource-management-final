using Microsoft.AspNetCore.Mvc;
using ResourceManagement.Business_logic_layer.Interfaces;
using ResourceManagement.Data_Access_Layer.DTOs;
using ResourceManagement.Data_Access_Layer.Models;
using AutoMapper;

namespace ResourceManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LeaveRequestController : ControllerBase
    {
        private readonly ILeaveRequestService _leaveRequestService;
        private readonly IMapper _mapper;

        public LeaveRequestController(ILeaveRequestService leaveRequestService, IMapper mapper)
        {
            _leaveRequestService = leaveRequestService;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllLeaveRequests()
        {
            var leaveRequests = await _leaveRequestService.GetAllLeaveRequests();
            var dtoList = _mapper.Map<IEnumerable<LeaveRequestDto>>(leaveRequests);
            return Ok(dtoList);
        }

        [HttpPost("by-id")]
        public async Task<IActionResult> GetLeaveRequestById([FromBody] LeaveRequestIdDto request)
        {
            var leaveRequest = await _leaveRequestService.GetLeaveRequestById(request.Id);
            if (leaveRequest == null) return NotFound();
            
            var dto = _mapper.Map<LeaveRequestDto>(leaveRequest);
            return Ok(dto);
        }

        [HttpPost("by-employee")]
        public async Task<IActionResult> GetLeaveRequestsByEmployeeId([FromBody] EmployeeIdDto request)
        {
            var leaveRequests = await _leaveRequestService.GetLeaveRequestsByEmployeeId(request.EmpId);
            var dtoList = _mapper.Map<IEnumerable<LeaveRequestDto>>(leaveRequests);
            return Ok(dtoList);
        }

        [HttpPost]
        public async Task<IActionResult> AddLeaveRequest(LeaveRequestDto leaveRequestDto)
        {
            var leaveRequest = _mapper.Map<LeaveRequest>(leaveRequestDto);
            var added = await _leaveRequestService.AddLeaveRequest(leaveRequest);
            var dto = _mapper.Map<LeaveRequestDto>(added);
            return Ok(dto);
        }

        [HttpPut]
        public async Task<IActionResult> UpdateLeaveRequest(LeaveRequestDto leaveRequestDto)
        {
            var leaveRequest = _mapper.Map<LeaveRequest>(leaveRequestDto);
            var updated = await _leaveRequestService.UpdateLeaveRequest(leaveRequest);
            var dto = _mapper.Map<LeaveRequestDto>(updated);
            return Ok(dto);
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteLeaveRequest([FromBody] LeaveRequestIdDto request)
        {
            var deleted = await _leaveRequestService.DeleteLeaveRequest(request.Id);
            return Ok(deleted);
        }
    }
}