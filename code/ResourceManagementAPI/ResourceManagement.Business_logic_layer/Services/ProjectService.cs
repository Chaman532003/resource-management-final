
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
        private readonly IProjectRepository _projectRepository;

        private readonly IMapper _mapper;
        public ProjectService(IProjectRepository projectRepository,IMapper mapper)
        {
            _projectRepository = projectRepository;
            _mapper = mapper;
        }
        public ProjectService(IProjectRepository projectRepository)
        {
            _projectRepository = projectRepository;
           
        }

        public async Task<IEnumerable<ProjectDto>> GetAllProjectsAsync()
        {
            var data = await _projectRepository.GetAllProjectsAsync();
            return _mapper.Map<IEnumerable<ProjectDto>>(data);
        }

        public async Task<ProjectDto?> GetProjectByIdAsync(ProjectIdDto idDto)
        {
            var entity = await _projectRepository.GetProjectByIdAsync(idDto.ProjId);
            return entity == null ? null : _mapper.Map<ProjectDto>(entity);
        }

        public async Task<ProjectDto?> AddProjectAsync(ProjectDto dto)
        {
            var project = _mapper.Map<Project>(dto);
            var createdProject = await _projectRepository.AddProjectAsync(project);
            return _mapper.Map<ProjectDto>(createdProject);
        }

        public async Task<bool> UpdateProjectAsync(ProjectDto dto)
        {

            var existing = await _projectRepository.GetProjectByIdAsync(dto.ProjId);
            if (existing == null) return false;

            var updatedProject = _mapper.Map<Project>(dto);
            await _projectRepository.UpdateProjectAsync(updatedProject);
            return true;
        }

        public async Task<bool> DeleteProjectAsync(ProjectIdDto idDto)
        {
            var result = await _projectRepository.DeleteProjectAsync(idDto.ProjId);
            return result ? true :false; 
        }
    }
}