using ResourceManagement.Data_Access_Layer.DTOs;

namespace ResourceManagement.Business_logic_layer.Interfaces
{
    public interface IPayRollService
    {
        Task<IEnumerable<PayrollDto>> GetAllPayRollAsync();
        Task<PayrollDto?> GetPayRollByIdAsync(GenericArgument argument);
        Task<IEnumerable<PayrollDto>> GetPayRollByEmployeeIdAsync(GenericArgument argument);
        Task<PayrollDto> CreatePayRollAsync(PayrollDto payroll);
        Task<PayrollDto> UpdatePayRollAsync(PayrollDto payroll);
        Task<bool> DeletePayRollAsync(GenericArgument argument);

    }
}
