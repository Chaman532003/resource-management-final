using ResourceManagementAPI.Models;

namespace ResourceManagementAPI.Interface
{
    public interface IEmployeeDetails
    {
        Task<Employee?> GetMyProfileAsync(int empId);
        Task<Employee?> UpdateMyProfileAsync(int empId, Employee updatedData);
        Task<IEnumerable<ProjectAssignment>> GetMyProjectAssignmentsAsync(int empId);
        Task<IEnumerable<BillingTrends>> GetMyBillingTrendsAsync(int empId);
        Task<IEnumerable<Alert>> GetMyAlertsAsync(int empId);
        Task MarkAlertAsReadAsync(int alertId);
        Task<IEnumerable<Report>> GetMyReportsAsync(int empId);
    }
}