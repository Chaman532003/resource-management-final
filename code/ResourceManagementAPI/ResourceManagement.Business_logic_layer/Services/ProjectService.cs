using ResourceManagement.Business_logic_layer.Interfaces;
using ResourceManagement.Data_Access_Layer.Interfaces;
using ResourceManagement.Data_Access_Layer.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ResourceManagement.Business_logic_layer.Services
{
    public class ProjectService : IProjectService
    {
        private readonly IProjectRepository _projectRepository;

        public ProjectService(IProjectRepository projectRepository)
        {
            _projectRepository = projectRepository;
        }

        public async Task<IEnumerable<Project>> GetAllProjectsAsync()
        {
            var data = await _projectRepository.GetAllProjectsAsync();
            return data;
        }

        public async Task<Project?> GetProjectByIdAsync(string projectId)
        {
            var entity = await _projectRepository.GetProjectByIdAsync(projectId);
            return entity == null ? null : entity;
        }

        public async Task<Project> CreateProjectAsync(Project dto)
        {
            await _projectRepository.CreateProjectAsync(dto);
            return dto;
        }

        public async Task<Project?> UpdateProjectAsync(Project dto)
        {
            var existing = await _projectRepository.GetProjectByIdAsync(dto.ProjId);
            if (existing == null) return null;

            await _projectRepository.UpdateProjectAsync(dto);
            return dto;
        }

        public async Task<Project> DeleteProjectAsync(string projectId)
        {
            var project = await _projectRepository.DeleteProjectAsync(projectId);
            return project;
        }
    }
}
