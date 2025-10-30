using AutoMapper;
using ResourceManagement.Business_logic_layer.Interfaces;
using ResourceManagement.Data_Access_Layer.DTOs;
using ResourceManagement.Data_Access_Layer.Interfaces;
using ResourceManagement.Data_Access_Layer.Models;

namespace ResourceManagement.Business_logic_layer.Services
{
    public class LeaveRequestService : ILeaveRequestService
    {
        private readonly ILeaveRequestRepository _leaveRequestRepository;
        private readonly IMapper _mapper;

        public LeaveRequestService(ILeaveRequestRepository leaveRequestRepository, IMapper mapper)
        {
            _leaveRequestRepository = leaveRequestRepository;
            _mapper = mapper;
        }

        public LeaveRequestService(ILeaveRequestRepository leaveRequestRepository)
        {
            _leaveRequestRepository = leaveRequestRepository;
           
        }

        public async Task<IEnumerable<LeaveRequestDto>> GetAllLeaveRequests()
        {
            var leaveRequests = await _leaveRequestRepository.GetAllLeaveRequests();
            return _mapper.Map<IEnumerable<LeaveRequestDto>>(leaveRequests);
        }

        public async Task<LeaveRequestDto?> GetLeaveRequestById(string id)
        {
            var leaveRequest = await _leaveRequestRepository.GetLeaveRequestById(id);
            return _mapper.Map<LeaveRequestDto?>(leaveRequest);
        }

        public async Task<IEnumerable<LeaveRequestDto>> GetLeaveRequestsByEmployeeId(string employeeId)
        {
            var leaveRequests = await _leaveRequestRepository.GetLeaveRequestsByEmployeeId(employeeId);
            return _mapper.Map<IEnumerable<LeaveRequestDto>>(leaveRequests);
        }

        public async Task<LeaveRequestDto> AddLeaveRequest(LeaveRequestDto leaveRequestDto)
        {
            var leaveRequest = _mapper.Map<LeaveRequest>(leaveRequestDto);
            leaveRequest.AppliedDate = DateTime.Now;
            leaveRequest.Status = "Pending";
            var added = await _leaveRequestRepository.AddLeaveRequest(leaveRequest);
            return _mapper.Map<LeaveRequestDto>(added);
        }

        public async Task<LeaveRequestDto> UpdateLeaveRequest(LeaveRequestDto leaveRequestDto)
        {
            var leaveRequest = _mapper.Map<LeaveRequest>(leaveRequestDto);
            var updated = await _leaveRequestRepository.UpdateLeaveRequest(leaveRequest);
            return _mapper.Map<LeaveRequestDto>(updated);
        }

        public async Task<bool> DeleteLeaveRequest(string id)
        {
            return await _leaveRequestRepository.DeleteLeaveRequest(id);
        }
    }
}
