using ResourceManagement.Data_Access_Layer.DTOs;

namespace ResourceManagement.Business_logic_layer.Interfaces
{
    public interface IProjectAssignmentService
    {
        Task<IEnumerable<ProjectAssignmentDto>> GetAllAssignmentsAsync();
        Task<ProjectAssignmentDto?> GetAssignmentByAssignmentIdAsync(ProjectAssignmentRequest request);
        Task<bool> AddProjectAssignmentAsync(ProjectAssignmentDto dto);
        Task<bool> UpdateAssignmentByAssignmentIdAsync(ProjectAssignmentDto dto);
        Task<bool> DeleteAssignmentByAssignmentIdAsync(ProjectAssignmentRequest request);
    }
}
