using AutoMapper;
using ResourceManagement.Business_logic_layer.Interfaces;
using ResourceManagement.Data_Access_Layer.DTOs;
using ResourceManagement.Data_Access_Layer.Interfaces;
using ResourceManagement.Data_Access_Layer.Models;
using Task = System.Threading.Tasks.Task;

namespace ResourceManagement.Business_logic_layer.Services
{
    public class ProjectService : IProjectService
    {
        private readonly IProjectRepository _repository;
        private readonly IMapper _mapper;

        public ProjectService(IProjectRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<ProjectDto>> GetAllProjectsAsync()
        {
            var projects = await _repository.GetAllProjectsAsync();
            return _mapper.Map<IEnumerable<ProjectDto>>(projects);
        }

        public async Task<ProjectDto?> GetProjectByIdAsync(ProjectIdDto idDto)
        {
            var project = await _repository.GetProjectByIdAsync(idDto.ProjId);
            return _mapper.Map<ProjectDto?>(project);
        }

        public async Task AddProjectAsync(ProjectDto projectDto)
        {
            var project = _mapper.Map<Project>(projectDto);
            await _repository.AddProjectAsync(project);
        }

        public async Task UpdateProjectAsync(ProjectDto projectDto)
        {
            var project = _mapper.Map<Project>(projectDto);
            await _repository.UpdateProjectAsync(project);
        }

        public async Task DeleteProjectAsync(ProjectIdDto idDto)
        {
            await _repository.DeleteProjectAsync(idDto.ProjId);
        }
    }
}
