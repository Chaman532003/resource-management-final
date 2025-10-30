using ResourceManagement.Data_Access_Layer.DTOs;
using ResourceManagement.Data_Access_Layer.Models;

namespace ResourceManagement.Business_logic_layer.Interfaces
{
    public interface IEmployeePerformanceService
    {
        Task<IEnumerable<EmployeePerformance>> GetAllEmployeePerformancesAsync();
        Task<EmployeePerformance?> GetEmployeePerformanceByPerformanceIdAsync(EmployeePerformanceRequest dto);
        Task<EmployeePerformance?> AddEmployeePerformanceAsync(EmployeePerformanceDto performancedto);
        Task<bool> UpdateEmployeePerformanceByPerformanceIdAsync(EmployeePerformanceDto performance);
        Task<bool> DeleteEmployeePerformanceByPerformanceIdAsync(EmployeePerformanceRequest dto);
    }
}
