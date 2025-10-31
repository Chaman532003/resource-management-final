using AutoMapper;
using ResourceManagement.Business_Logic_Layer.Services.Interfaces;
using ResourceManagement.Data_Access_Layer.DTOs;
using ResourceManagement.Data_Access_Layer.Interfaces;
using ResourceManagement.Data_Access_Layer.Models;

namespace ResourceManagement.Business_Logic_Layer.Services.Implementations
{
    public class InternPerformanceService : IInternPerformanceService
    {
        private readonly IInternPerformanceRepository _repository;
        private readonly IMapper _mapper;

        public InternPerformanceService(IInternPerformanceRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public InternPerformanceService(IInternPerformanceRepository repository)
        {
            _repository = repository;
           
        }

        public async Task<IEnumerable<InternPerformanceDTO>> GetAllPerformancesAsync(string sortColumn, string sortOrder)
        {
            var list = await _repository.GetPerformancesAllAsync(sortColumn, sortOrder);
            return _mapper.Map<IEnumerable<InternPerformanceDTO>>(list);
        }

        public async Task<InternPerformanceDTO?> GetPerformanceByIdAsync(string id)
        {
            var entity = await _repository.GetPerformanceByIdAsync(id);
            return _mapper.Map<InternPerformanceDTO?>(entity);
        }

        public async Task<IEnumerable<InternPerformanceDTO>> GetPerformancesByInternIdAsync(string internId)
        {
            var list = await _repository.GetPerformancesByInternIdAsync(internId);
            return _mapper.Map<IEnumerable<InternPerformanceDTO>>(list);
        }

        public async Task<InternPerformanceDTO> CreatePerformanceAsync(InternPerformanceDTO dto)
        {
            var entity = _mapper.Map<InternPerformance>(dto);
            var created = await _repository.CreatePerformanceAsync(entity);
            return _mapper.Map<InternPerformanceDTO>(created);
        }

        public async Task<InternPerformanceDTO?> UpdatePerformanceAsync(InternPerformanceDTO dto)
        {
            var entity = _mapper.Map<InternPerformance>(dto);
            var updated = await _repository.UpdatePerformanceAsync(entity);
            return _mapper.Map<InternPerformanceDTO?>(updated);
        }

        public async Task<InternPerformanceDTO?> DeletePerformanceAsync(string id)
        {
            var deleted = await _repository.DeletePerformanceAsync(id);
            return _mapper.Map<InternPerformanceDTO?>(deleted);
        }
    }
}
