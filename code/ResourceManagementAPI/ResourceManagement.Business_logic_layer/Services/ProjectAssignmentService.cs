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

        public async Task<IEnumerable<ProjectAssignmentDto>> GetAllAssignmentsAsync()
        {
            var assignments = await _repository.GetAllAssignmentsAsync();
            return _mapper.Map<IEnumerable<ProjectAssignmentDto>>(assignments);
        }

        public async Task<ProjectAssignmentDto?> GetAssignmentByAssignmentIdAsync(ProjectAssignmentRequest request)
        {
            var assignment = await _repository.GetAssignmentByAssignmentIdAsync(request);
            return _mapper.Map<ProjectAssignmentDto>(assignment);
        }

        public async Task<bool> AddProjectAssignmentAsync(ProjectAssignmentDto assignmentDto)
        {
            var assignment = _mapper.Map<ProjectAssignment>(assignmentDto);
            return await _repository.AddProjectAssignmentAsync(assignment);
        }

        public async Task<bool> UpdateAssignmentByAssignmentIdAsync(ProjectAssignmentDto assignmentDto)
        {
            var assignment = _mapper.Map<ProjectAssignment>(assignmentDto);
            return await _repository.UpdateAssignmentByAssignmentIdAsync(assignment);
        }

        public async Task<bool> DeleteAssignmentByAssignmentIdAsync(ProjectAssignmentRequest request)
        {
            return await _repository.DeleteAssignmentByAssignmentIdAsync(request);
        }
    }
}
