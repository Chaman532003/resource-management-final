using Microsoft.AspNetCore.Mvc;
using ResourceManagement.Business_logic_layer.Interfaces;
using ResourceManagement.Data_Access_Layer.DTOs;
using System.Threading.Tasks;

namespace ResourceManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProjectController : ControllerBase
    {
        private readonly IProjectService _projectService;

        public ProjectController(IProjectService projectService)
        {
            _projectService = projectService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllProjects()
        {
            var projects = await _projectService.GetAllProjectsAsync();
            return Ok(projects);
        }

        [HttpPost("GetById")]
        public async Task<IActionResult> GetProjectById([FromBody] ProjectIdDto idDto)
        {
            var project = await _projectService.GetProjectByIdAsync(idDto);
            if (project == null)
                return NotFound($"Project with ID {idDto.ProjId} not found.");

            return Ok(project);
        }

        [HttpPost]
        public async Task<IActionResult> AddProject([FromBody] ProjectDto dto)
        {
            await _projectService.AddProjectAsync(dto);
            return Ok("Project added successfully.");
        }

        [HttpPut]
        public async Task<IActionResult> UpdateProject([FromBody] ProjectDto dto)
        {
            await _projectService.UpdateProjectAsync(dto);
            return Ok("Project updated successfully.");
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteProject([FromBody] ProjectIdDto idDto)
        {
            await _projectService.DeleteProjectAsync(idDto);
            return Ok("Project deleted successfully.");
        }
    }
}
