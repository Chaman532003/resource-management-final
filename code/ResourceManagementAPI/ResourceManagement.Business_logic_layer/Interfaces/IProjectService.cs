using ResourceManagement.Data_Access_Layer.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ResourceManagement.Business_logic_layer.Interfaces
{
    public interface IProjectService
    {
        Task<IEnumerable<ProjectDto>> GetAllProjectsAsync();
        Task<ProjectDto?> GetProjectByIdAsync(ProjectIdDto idDto);
        Task AddProjectAsync(ProjectDto projectDto);
        Task UpdateProjectAsync(ProjectDto projectDto);
        Task DeleteProjectAsync(ProjectIdDto idDto);
    }
}
