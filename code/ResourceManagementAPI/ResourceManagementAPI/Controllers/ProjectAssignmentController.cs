using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ResourceManagement.Business_logic_layer.Interfaces;
using ResourceManagement.Data_Access_Layer.DTOs;
using ResourceManagement.Data_Access_Layer.Models;

namespace ResourceManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProjectAssignmentController : ControllerBase
    {
        private readonly IProjectAssignmentService _service;
        private readonly IMapper _mapper;

        public ProjectAssignmentController(IProjectAssignmentService service, IMapper mapper)
        {
            _service = service;
            _mapper = mapper;
        }

        [HttpGet("get-all")]
        public async Task<IActionResult> GetAllAssignments()
        {
            var assignments = await _service.GetAllAssignmentsAsync();
            var dtoList = _mapper.Map<IEnumerable<ProjectAssignmentDto>>(assignments);
            return Ok(dtoList);
        }

        [HttpGet("get-by-id")]
        public async Task<IActionResult> GetAssignmentByAssignmentId([FromBody] ProjectAssignmentRequest request)
        {
            if (request == null || string.IsNullOrEmpty(request.AssignmentId))
                return BadRequest("AssignmentId is required.");

            var assignment = await _service.GetAssignmentByAssignmentIdAsync(request);
            if (assignment == null)
                return NotFound("Assignment not found.");

            var dto = _mapper.Map<ProjectAssignmentDto>(assignment);
            return Ok(dto);
        }

        [HttpPost("add")]
        public async Task<IActionResult> AddProjectAssignment([FromBody] ProjectAssignmentDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var assignment = _mapper.Map<ProjectAssignment>(dto);
            var result = await _service.AddProjectAssignmentAsync(assignment);

            return result ? Ok("Assignment added successfully.") : BadRequest("Failed to add assignment.");
        }

        [HttpPut("update")]
        public async Task<IActionResult> UpdateAssignmentByAssignmentId([FromBody] ProjectAssignmentDto dto)
        {
            if (dto == null || string.IsNullOrEmpty(dto.AssignmentId))
                return BadRequest("AssignmentId is required.");

            var existing = await _service.GetAssignmentByAssignmentIdAsync(
                new ProjectAssignmentRequest { AssignmentId = dto.AssignmentId }
            );

            if (existing == null)
                return NotFound("Assignment not found.");

            _mapper.Map(dto, existing); 
            var result = await _service.UpdateAssignmentByAssignmentIdAsync(existing);

            return result
                ? Ok("Assignment updated successfully.")
                : BadRequest("Failed to update assignment.");
        }


        [HttpDelete("delete")]
        public async Task<IActionResult> DeleteAssignmentByAssignmentId([FromBody] ProjectAssignmentRequest request)
        {
            if (request == null || string.IsNullOrEmpty(request.AssignmentId))
                return BadRequest("AssignmentId is required.");

            var result = await _service.DeleteAssignmentByAssignmentIdAsync(request);
            return result ? Ok("Assignment deleted successfully.") : NotFound("Assignment not found.");
        }
    }
}

