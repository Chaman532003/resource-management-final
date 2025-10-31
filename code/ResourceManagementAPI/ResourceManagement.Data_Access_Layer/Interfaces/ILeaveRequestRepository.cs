using ResourceManagement.Data_Access_Layer.Models;

namespace ResourceManagement.Data_Access_Layer.Interfaces
{
    public interface ILeaveRequestRepository
    {
        Task<IEnumerable<LeaveRequest>> GetAllLeaveRequests();
        Task<LeaveRequest> GetLeaveRequestById(string id);
        Task<IEnumerable<LeaveRequest>> GetLeaveRequestsByEmployeeId(string employeeId);
        Task<LeaveRequest> AddLeaveRequest(LeaveRequest leaveRequest);
        Task<LeaveRequest> UpdateLeaveRequest(LeaveRequest leaveRequest);
        Task<bool> DeleteLeaveRequest(string id);
    }
}