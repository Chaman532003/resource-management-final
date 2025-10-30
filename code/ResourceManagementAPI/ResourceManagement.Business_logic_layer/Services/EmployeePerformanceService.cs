using AutoMapper;
using ResourceManagement.Business_logic_layer.Interfaces;
using ResourceManagement.Data_Access_Layer.DTOs;
using ResourceManagement.Data_Access_Layer.Interfaces;
using ResourceManagement.Data_Access_Layer.Models;
using System.Net.WebSockets;
using Task=System.Threading.Tasks.Task;
namespace ResourceManagement.Business_logic_layer.Services
{
    public class EmployeePerformanceService : IEmployeePerformanceService
    {
        private readonly IEmployeePerformanceRepository _repository;
        private readonly IMapper _mapper;

        public EmployeePerformanceService(IEmployeePerformanceRepository repository,IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<EmployeePerformance>> GetAllEmployeePerformancesAsync()
        {
            return await _repository.GetAllEmployeePerformancesAsync();
        }

        public async Task<EmployeePerformance?> GetEmployeePerformanceByPerformanceIdAsync(EmployeePerformanceRequest dto)
        {
            return await _repository.GetEmployeePerformanceByPerformanceIdAsync(dto);
        }

        public async Task AddEmployeePerformanceAsync(EmployeePerformanceDto performance)
        {
            var performanceModel=_mapper.Map<EmployeePerformance>(performance);
             await _repository.AddEmployeePerformanceAsync(performanceModel);
        }

        public async Task<bool> UpdateEmployeePerformanceByPerformanceIdAsync(EmployeePerformanceDto performance)
        {
            var performanceModel = _mapper.Map<EmployeePerformance>(performance);
            var result = await _repository.UpdateEmployeePerformanceByPerformanceIdAsync(performanceModel);
            return result ? true : false;
        }

        public async Task<bool> DeleteEmployeePerformanceByPerformanceIdAsync(EmployeePerformanceRequest dto)
        {


            var result=await _repository.DeleteEmployeePerformanceByPerformanceIdAsync(dto.EmpPerfId);
            return result ? true : false;
        }
    }
}
