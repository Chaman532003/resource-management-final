using ResourceManagement.Business_logic_layer.Interfaces;
using ResourceManagement.Data_Access_Layer.Interfaces;
using ResourceManagement.Data_Access_Layer.Models;

namespace ResourceManagement.Business_logic_layer.Services
{
    public class LeaveRequestService : ILeaveRequestService
    {
        private readonly ILeaveRequestRepository _leaveRequestRepository;

        public LeaveRequestService(ILeaveRequestRepository leaveRequestRepository)
        {
            _leaveRequestRepository = leaveRequestRepository;
        }

        public async Task<IEnumerable<LeaveRequest>> GetAllLeaveRequests()
        {
            return await _leaveRequestRepository.GetAllLeaveRequests();
        }

        public async Task<LeaveRequest> GetLeaveRequestById(string id)
        {
            return await _leaveRequestRepository.GetLeaveRequestById(id);
        }

        public async Task<IEnumerable<LeaveRequest>> GetLeaveRequestsByEmployeeId(string employeeId)
        {
            return await _leaveRequestRepository.GetLeaveRequestsByEmployeeId(employeeId);
        }

        public async Task<LeaveRequest> AddLeaveRequest(LeaveRequest leaveRequest)
        {
            leaveRequest.AppliedDate = DateTime.Now;
            leaveRequest.Status = "Pending";
            return await _leaveRequestRepository.AddLeaveRequest(leaveRequest);
        }

        public async Task<LeaveRequest> UpdateLeaveRequest(LeaveRequest leaveRequest)
        {
            return await _leaveRequestRepository.UpdateLeaveRequest(leaveRequest);
        }

        public async Task<bool> DeleteLeaveRequest(string id)
        {
            return await _leaveRequestRepository.DeleteLeaveRequest(id);
        }
    }
}