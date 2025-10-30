using ResourceManagement.Data_Access_Layer.DTOs;

namespace ResourceManagement.Business_logic_layer.Interfaces
{
    public interface ILeaveRequestService
    {
        Task<IEnumerable<LeaveRequestDto>> GetAllLeaveRequests();
        Task<LeaveRequestDto?> GetLeaveRequestById(string id);
        Task<IEnumerable<LeaveRequestDto>> GetLeaveRequestsByEmployeeId(string employeeId);
        Task<LeaveRequestDto> AddLeaveRequest(LeaveRequestDto leaveRequestDto);
        Task<LeaveRequestDto> UpdateLeaveRequest(LeaveRequestDto leaveRequestDto);
        Task<bool> DeleteLeaveRequest(string id);
    }
}
