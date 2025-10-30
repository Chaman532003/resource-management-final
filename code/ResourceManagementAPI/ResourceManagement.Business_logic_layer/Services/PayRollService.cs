using AutoMapper;
using ResourceManagement.Business_logic_layer.Interfaces;
using ResourceManagement.Data_Access_Layer.DTOs;
using ResourceManagement.Data_Access_Layer.Interfaces;
using ResourceManagement.Data_Access_Layer.Models;

namespace ResourceManagement.Business_logic_layer.Services
{
    public class PayRollService : IPayRollService
    {
        private readonly IPayRollRepository _payrollRepository;
        private readonly IMapper _mapper;

        public PayRollService(IPayRollRepository payrollRepository, IMapper mapper)
        {
            _payrollRepository = payrollRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<PayrollDto>> GetAllPayRollAsync()
        {
            var payrolls = await _payrollRepository.GetAllPayRollAsync();
            return _mapper.Map<IEnumerable<PayrollDto>>(payrolls);
        }

        public async Task<PayrollDto?> GetPayRollByIdAsync(string payrollId)
        {
            var payroll = await _payrollRepository.GetPayRollByIdAsync(payrollId);
            return payroll == null ? null : _mapper.Map<PayrollDto>(payroll);
        }

        public async Task<IEnumerable<PayrollDto>> GetPayRollByEmployeeIdAsync(string employeeId)
        {
            var payrolls = await _payrollRepository.GetPayRollByEmployeeIdAsync(employeeId);
            return _mapper.Map<IEnumerable<PayrollDto>>(payrolls);
        }

        public async Task<PayrollDto> CreatePayRollAsync(PayrollDto payrollDto)
        {
            var entity = _mapper.Map<Payroll>(payrollDto);
            var created = await _payrollRepository.CreatePayRollAsync(entity);
            return _mapper.Map<PayrollDto>(created);
        }

        public async Task<PayrollDto?> UpdatePayRollAsync(PayrollDto payrollDto)
        {
            var existing = await _payrollRepository.GetPayRollByIdAsync(payrollDto.PayrollId);
            if (existing == null)
                return null;

            var entity = _mapper.Map<Payroll>(payrollDto);
            var updated = await _payrollRepository.UpdatePayRollAsync(entity);
            return _mapper.Map<PayrollDto>(updated);
        }

        public async Task<bool> DeletePayRollAsync(string payrollId)
        {
            var deleted = await _payrollRepository.DeletePayRollAsync(payrollId);
            return deleted != null;
        }
    }
}
