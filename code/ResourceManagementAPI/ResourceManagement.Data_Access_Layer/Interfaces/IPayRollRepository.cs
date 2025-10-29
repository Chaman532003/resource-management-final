using ResourceManagement.Data_Access_Layer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ResourceManagement.Data_Access_Layer.Interfaces
{
    public interface IPayRollRepository
    {
        
        Task<IEnumerable<Payroll>> GetAllPayRollAsync();
        Task<Payroll?> GetPayRollByIdAsync(string payrollId);
        Task<IEnumerable<Payroll>> GetPayRollByEmployeeIdAsync(string employeeId);
        Task<Payroll> CreatePayRollAsync(Payroll payroll);
        Task<Payroll> UpdatePayRollAsync(Payroll payroll);
        Task<Payroll> DeletePayRollAsync(string payrollId);
    }
}
