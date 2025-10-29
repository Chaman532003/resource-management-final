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
    public class ProjectAssignmentService : IProjectAssignmentService
    {
        private readonly IProjectAssignmentRepository _repository;

        public ProjectAssignmentService(IProjectAssignmentRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<ProjectAssignment>> GetAllAssignmentsAsync()
        {
            return await _repository.GetAllAssignmentsAsync();
        }

        public async Task<ProjectAssignment?> GetAssignmentByAssignmentIdAsync(ProjectAssignmentRequest request)
        {
            return await _repository.GetAssignmentByAssignmentIdAsync(request);
        }

        public async Task<bool> AddProjectAssignmentAsync(ProjectAssignment assignment)
        {
            return await _repository.AddProjectAssignmentAsync(assignment);
        }

        public async Task<bool> UpdateAssignmentByAssignmentIdAsync(ProjectAssignment assignment)
        {
            return await _repository.UpdateAssignmentByAssignmentIdAsync(assignment);
        }

        public async Task<bool> DeleteAssignmentByAssignmentIdAsync(ProjectAssignmentRequest request)
        {
            return await _repository.DeleteAssignmentByAssignmentIdAsync(request);
        }
    }
}
