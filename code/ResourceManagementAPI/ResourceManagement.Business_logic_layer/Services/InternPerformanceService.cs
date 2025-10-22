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

        public Task<IEnumerable<InternPerformance>> GetAllAsync(string sortColumn, string sortOrder)
            => _repository.GetAllAsync(sortColumn, sortOrder);

        public Task<InternPerformance?> GetByIdAsync(string id)
            => _repository.GetByIdAsync(id);

        public Task<IEnumerable<InternPerformance>> GetByInternIdAsync(string internId)
            => _repository.GetByInternIdAsync(internId);

        public Task<InternPerformance> AddAsync(InternPerformance entity)
            => _repository.AddAsync(entity);

        public Task<InternPerformance?> UpdateAsync(string id, InternPerformance entity)
            => _repository.UpdateAsync(id, entity);

        public Task<InternPerformance> DeleteAsync(string id)
            => _repository.DeleteAsync(id);
    }
}
