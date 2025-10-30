using ResourceManagement.Data_Access_Layer.DTOs;

namespace ResourceManagement.Business_logic_layer.Interfaces
{
    public interface IPayRollService
    {
        Task<IEnumerable<PayrollDto>> GetAllPayRollAsync();
        Task<PayrollDto?> GetPayRollByIdAsync(string payrollId);
        Task<IEnumerable<PayrollDto>> GetPayRollByEmployeeIdAsync(string employeeId);
        Task<PayrollDto> CreatePayRollAsync(PayrollDto payroll);
        Task<PayrollDto> UpdatePayRollAsync(PayrollDto payroll);
        Task<PayrollDto> DeletePayRollAsync(string payrollId);
    }
}
