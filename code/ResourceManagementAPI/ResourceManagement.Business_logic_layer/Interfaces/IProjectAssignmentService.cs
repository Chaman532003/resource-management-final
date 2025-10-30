using ResourceManagement.Data_Access_Layer.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ResourceManagement.Business_logic_layer.Interfaces
{
    public interface IProjectAssignmentService
    {
        Task<IEnumerable<ProjectAssignmentDto>> GetAllAssignmentsAsync();
        Task<ProjectAssignmentDto?> GetAssignmentByAssignmentIdAsync(ProjectAssignmentRequest request);
        Task<bool> AddProjectAssignmentAsync(ProjectAssignmentDto assignmentDto);
        Task<bool> UpdateAssignmentByAssignmentIdAsync(ProjectAssignmentDto assignmentDto);
        Task<bool> DeleteAssignmentByAssignmentIdAsync(ProjectAssignmentRequest request);
    }
}
