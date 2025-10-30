using AutoMapper;
using ResourceManagement.Business_logic_layer.Interfaces;
using ResourceManagement.Data_Access_Layer.DTOs;
using ResourceManagement.Data_Access_Layer.Interfaces;
using ResourceManagement.Data_Access_Layer.Models;

namespace ResourceManagement.Business_logic_layer.Services
{
    public class PayRollService:IPayRollService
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
            var data = await _payrollRepository.GetAllPayRollAsync();
            return _mapper.Map<IEnumerable<PayrollDto>>(data);
        }

        public async Task<PayrollDto?> GetPayRollByIdAsync(string payrollId)
        {
            var entity = await _payrollRepository.GetPayRollByIdAsync(payrollId);
            return _mapper.Map<PayrollDto?>(entity);
        }

        public async Task<IEnumerable<PayrollDto>> GetPayRollByEmployeeIdAsync(string employeeId)
        {
            var data = await _payrollRepository.GetPayRollByEmployeeIdAsync(employeeId);
            return _mapper.Map<IEnumerable<PayrollDto>>(data);
        }

        public async Task<PayrollDto> CreatePayRollAsync(PayrollDto dto)
        {
            var payroll = _mapper.Map<Payroll>(dto);
            var created = await _payrollRepository.CreatePayRollAsync(payroll);
            return _mapper.Map<PayrollDto>(created);
        }

        public async Task<PayrollDto> UpdatePayRollAsync(PayrollDto dto)
        {
            var existing = await _payrollRepository.GetPayRollByIdAsync(dto.PayrollId);
            if (existing == null) return null;

            var payroll = _mapper.Map<Payroll>(dto);
            var updated = await _payrollRepository.UpdatePayRollAsync(payroll);
            return _mapper.Map<PayrollDto>(updated);
        }

        public async Task<PayrollDto> DeletePayRollAsync(string payrollId)
        {
            var payroll = await _payrollRepository.DeletePayRollAsync(payrollId);
            return _mapper.Map<PayrollDto>(payroll);
        }



    }
}
