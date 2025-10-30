using AutoMapper;
using ResourceManagement.Business_logic_layer.Interfaces;
using ResourceManagement.Data_Access_Layer.DTOs;
using ResourceManagement.Data_Access_Layer.Interfaces;
using ResourceManagement.Data_Access_Layer.Models;
using System.Collections.Generic;
using System.Threading.Tasks;


namespace ResourceManagement.Business_logic_layer.Services
{
    public class ProjectAssignmentService : IProjectAssignmentService
    {
        private readonly IProjectAssignmentRepository _repository;
        private readonly IMapper _mapper;

        public ProjectAssignmentService(IProjectAssignmentRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public ProjectAssignmentService(IProjectAssignmentRepository repository)
        {
            _repository = repository;
            
        }

        public async Task<IEnumerable<ProjectAssignmentDto>> GetAllAssignmentsAsync()
        {
            var assignments = await _repository.GetAllAssignmentsAsync();
            return _mapper.Map<IEnumerable<ProjectAssignmentDto>>(assignments);
        }
        public async Task<ProjectAssignmentDto?> GetAssignmentByAssignmentIdAsync(ProjectAssignmentRequest request)
        {
            var assignment = await _repository.GetAssignmentByAssignmentIdAsync(request);
            return assignment == null ? null : _mapper.Map<ProjectAssignmentDto>(assignment);
        }

        public async Task<bool> AddProjectAssignmentAsync(ProjectAssignmentDto dto)
        {
            var entity = _mapper.Map<ProjectAssignment>(dto);
            return await _repository.AddProjectAssignmentAsync(entity);
        }

        public async Task<bool> UpdateAssignmentByAssignmentIdAsync(ProjectAssignmentDto dto)
        {
            var existing = await _repository.GetAssignmentByAssignmentIdAsync(
                new ProjectAssignmentRequest { AssignmentId = dto.AssignmentId }
            );

            if (existing == null)
                return false;

            var entity = _mapper.Map<ProjectAssignment>(dto);
            return await _repository.UpdateAssignmentByAssignmentIdAsync(entity);
        }

        public async Task<bool> DeleteAssignmentByAssignmentIdAsync(ProjectAssignmentRequest request)
        {
            return await _repository.DeleteAssignmentByAssignmentIdAsync(request);
        }
    }
}
