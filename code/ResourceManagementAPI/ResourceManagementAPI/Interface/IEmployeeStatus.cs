using ResourceManagementAPI.Models;

namespace ResourceManagementAPI.Interface
{
    public interface IEmployeeStatus
    {
        Task<IEnumerable<EmployeeStatus>> GetEmployeeStatuses();
        Task<EmployeeStatus?> GetEmployeeStatusById(int empId);

        Task<EmployeeStatus> AddEmployeeStatus(EmployeeStatus employeeStatus);

        Task<EmployeeStatus?> UpdateEmployeeStatus(int empId, EmployeeStatus employeeStatus);

        Task<bool> DeleteEmployeeStatus(int empId);

        Task NotifyHrForNewEmployeeAsync(Employee employee);

        Task NotifyHrForStatusChangeAsync(EmployeeStatus oldStatus, EmployeeStatus newStatus);

    }
}
