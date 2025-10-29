using ResourceManagement.Business_logic_layer.Interfaces;
using ResourceManagement.Data_Access_Layer.DTOs;
using ResourceManagement.Data_Access_Layer.Interfaces;
using ResourceManagement.Data_Access_Layer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ResourceManagement.Business_logic_layer.Services
{
    public class EmployeePerformanceService : IEmployeePerformanceService
    {
        private readonly IEmployeePerformanceRepository _repository;

        public EmployeePerformanceService(IEmployeePerformanceRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<EmployeePerformance>> GetAllEmployeePerformancesAsync()
        {
            return await _repository.GetAllEmployeePerformancesAsync();
        }

        public async Task<EmployeePerformance?> GetEmployeePerformanceByPerformanceIdAsync(EmployeePerformanceRequest request)
        {
            return await _repository.GetEmployeePerformanceByPerformanceIdAsync(request);
        }

        public async Task<bool> AddEmployeePerformanceAsync(EmployeePerformance performance)
        {
            return await _repository.AddEmployeePerformanceAsync(performance);
        }

        public async Task<bool> UpdateEmployeePerformanceByPerformanceIdAsync(EmployeePerformance performance)
        {
            return await _repository.UpdateEmployeePerformanceByPerformanceIdAsync(performance);
        }

        public async Task<bool> DeleteEmployeePerformanceByPerformanceIdAsync(EmployeePerformanceRequest request)
        {
            return await _repository.DeleteEmployeePerformanceByPerformanceIdAsync(request);
        }
    }
}
