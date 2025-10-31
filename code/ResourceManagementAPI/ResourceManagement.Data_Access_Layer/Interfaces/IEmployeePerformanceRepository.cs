using ResourceManagement.Data_Access_Layer.DTOs;
using ResourceManagement.Data_Access_Layer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Task=System.Threading.Tasks.Task;

namespace ResourceManagement.Data_Access_Layer.Interfaces
{
    public interface IEmployeePerformanceRepository
    {
        Task<IEnumerable<EmployeePerformance>> GetAllEmployeePerformancesAsync();
        Task<EmployeePerformance?> GetEmployeePerformanceByPerformanceIdAsync(EmployeePerformanceRequest dto);
        Task<EmployeePerformance>  AddEmployeePerformanceAsync(EmployeePerformance performance);
        Task<bool> UpdateEmployeePerformanceByPerformanceIdAsync(EmployeePerformance performance);
        Task<bool> DeleteEmployeePerformanceByPerformanceIdAsync(EmployeePerformanceRequest dto );
    }
}
