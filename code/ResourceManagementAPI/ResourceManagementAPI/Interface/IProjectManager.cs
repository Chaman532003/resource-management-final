using ResourceManagementAPI.Models;

namespace ResourceManagementAPI.Interface
{
    

        public interface IProjectManager
        {
            Task<IEnumerable<Project>> GetAllProjectsAsync();

            Task<Project> GetProjectByIdAsync(int projectId);

            Task<bool> AddProjectAsync(Project project);

            Task<bool> UpdateProjectAsync(Project project);

            Task<bool> DeleteProjectAsync(int projectId);
        }
    }

