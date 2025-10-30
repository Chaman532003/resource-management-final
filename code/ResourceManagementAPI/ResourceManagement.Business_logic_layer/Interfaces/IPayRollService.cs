using ResourceManagement.Data_Access_Layer.DTOs;

namespace ResourceManagement.Business_logic_layer.Interfaces
{
    public interface IPayRollService
    {
        Task<IEnumerable<PayrollDto>> GetAllPayRollAsync();
        Task<PayrollDto?> GetPayRollByIdAsync(string payrollId);
        Task<IEnumerable<PayrollDto>> GetPayRollByEmployeeIdAsync(string employeeId);
        Task<PayrollDto> CreatePayRollAsync(PayrollDto payrollDto);
        Task<PayrollDto?> UpdatePayRollAsync(PayrollDto payrollDto);
        Task<bool> DeletePayRollAsync(string payrollId);
    }
}
