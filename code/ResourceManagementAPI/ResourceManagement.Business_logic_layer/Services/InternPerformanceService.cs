using ResourceManagement.Business_Logic_Layer.Services.Interfaces;
using ResourceManagement.Data_Access_Layer.Interfaces;
using ResourceManagement.Data_Access_Layer.Models;
using ResourceManagement.Data_Access_Layer.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ResourceManagement.Business_Logic_Layer.Services.Implementations
{
    public class InternPerformanceService : IInternPerformanceService
    {
        private readonly IInternPerformanceRepository _repository;

        public InternPerformanceService(IInternPerformanceRepository repository)
        {
            _repository = repository;
        }

        public Task<IEnumerable<InternPerformance>> GetAllPerformancesAsync(string sortColumn, string sortOrder)
            => _repository.GetPerformancesAllAsync(sortColumn, sortOrder);

        public Task<InternPerformance?> GetPerformanceByIdAsync(string id)
            => _repository.GetPerformanceByIdAsync(id);

        public Task<IEnumerable<InternPerformance>> GetPerformancesByInternIdAsync(string internId)
            => _repository.GetPerformancesByInternIdAsync(internId);

        public Task<InternPerformance> CreatePerformanceAsync(InternPerformance entity)
            => _repository.CreatePerformanceAsync(entity);

        public Task<InternPerformance> UpdatePerformanceAsync(InternPerformance entity)
            => _repository.UpdatePerformanceAsync(entity);

        public Task<InternPerformance> DeletePerformanceAsync(string id)
            => _repository.DeletePerformanceAsync(id);

        
    }
}
