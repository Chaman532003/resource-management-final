using Microsoft.AspNetCore.Mvc;
using AutoMapper;
using ResourceManagement.Business_logic_layer.Interfaces;
using ResourceManagement.Data_Access_Layer.DTOs;
using ResourceManagement.Data_Access_Layer.Models;

namespace ResourceManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProjectController : ControllerBase
    {
        private readonly IProjectService _service;
        private readonly IMapper _mapper;

        public ProjectController(IProjectService service, IMapper mapper)
        {
            _service = service;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProjectDto>>> GetAll()
        {
            var projects = await _service.GetAllAsync();
            var result = _mapper.Map<IEnumerable<ProjectDto>>(projects);
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ProjectDto>> GetById(GenericArgument arg)
        {
            var project = await _service.GetByAsync(arg.argument);
            if (project == null)
                return NotFound();

            var result = _mapper.Map<ProjectDto>(project);
            return Ok(result);
        }

        [HttpPost]
        public async Task<ActionResult> Add(ProjectDto projectDto)
        {
            var project = _mapper.Map<Project>(projectDto);
            project.ProjId = Guid.NewGuid().ToString();

            await _service.AddAsync(project);
            return Ok(new { message = "Project added successfully." });
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> Update(string id, ProjectDto projectDto)
        {
            if (id != projectDto.ProjId)
                return BadRequest();

            var project = _mapper.Map<Project>(projectDto);
            await _service.UpdateAsync(project);
            return Ok(new { message = "Project updated successfully." });
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(string id)
        {
            await _service.DeleteAsync(id);
            return Ok(new { message = "Project deleted successfully." });
        }
    }
}
