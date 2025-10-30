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

        public PayRollService(IPayRollRepository payrollRepository)
        {
            _payrollRepository = payrollRepository;
            
        }

        public async Task<IEnumerable<PayrollDto>> GetAllPayRollAsync()
        {

            var data = await _payrollRepository.GetAllPayRollAsync();
            return _mapper.Map<IEnumerable<PayrollDto>>(data);

        }

        public async Task<PayrollDto?> GetPayRollByIdAsync(GenericArgument argument)
        {

            var payroll = await _payrollRepository.GetPayRollByIdAsync(argument.argument);
            return payroll == null ? null : _mapper.Map<PayrollDto>(payroll);

        }

        public async Task<IEnumerable<PayrollDto>> GetPayRollByEmployeeIdAsync(GenericArgument argument)
        {
            var data = await _payrollRepository.GetPayRollByEmployeeIdAsync(argument.argument);
            return _mapper.Map<IEnumerable<PayrollDto>>(data);
        }

        public async Task<PayrollDto> CreatePayRollAsync(PayrollDto dto)
        {
            var payroll = _mapper.Map<Payroll>(dto);
            var created = await _payrollRepository.CreatePayRollAsync(payroll);
            return _mapper.Map<PayrollDto>(created);
        }

       

        public async Task<PayrollDto?> UpdatePayRollAsync(PayrollDto payrollDto)

        {
            var existing = await _payrollRepository.GetPayRollByIdAsync(payrollDto.PayrollId);
            if (existing == null)
                return null;

            var payroll = _mapper.Map<Payroll>(payrollDto);
            var updated = await _payrollRepository.UpdatePayRollAsync(payroll);
            return _mapper.Map<PayrollDto>(updated);
        }

        public async Task<bool> DeletePayRollAsync(GenericArgument argument)
        {
            var payroll = await _payrollRepository.DeletePayRollAsync(argument.argument);
            return payroll != null;
        }

       
    }
}
