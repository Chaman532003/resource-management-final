using ResourceManagement.Data_Access_Layer.DTOs;

namespace ResourceManagement.Business_logic_layer.Interfaces
{
    public interface IProjectService
    {
        Task<IEnumerable<ProjectDto>> GetAllProjectsAsync();
        Task<ProjectDto?> GetProjectByIdAsync(ProjectIdDto idDto);
        Task<ProjectDto?> AddProjectAsync(ProjectDto dto);
        Task<bool> UpdateProjectAsync(ProjectDto dto);
        Task<bool> DeleteProjectAsync(ProjectIdDto idDto);
    }
}
