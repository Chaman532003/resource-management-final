//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Mvc;
//using ResourceManagement.Business_logic_layer.Interfaces;
//using ResourceManagement.Data_Access_Layer.DTOs;

//namespace ResourceManagementAPI.Controllers
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    public class ResourceManagerController : ControllerBase
//    {
//        private readonly IResourceManagerService _service;

//        public ResourceManagerController(IResourceManagerService service)
//        {
//            _service = service;
//        }

//        [HttpGet("employees")]
//        public async Task<IActionResult> GetAllEmployees()
//        {
//            var employees = await _service.GetAllEmployeesAsync();
//            return Ok(employees);
//        }

//        [HttpGet("employees/{empId}")]
//        public async Task<IActionResult> GetEmployeeById(string empId)
//        {
//            var employee = await _service.GetEmployeeByIdAsync(empId);
//            return employee == null ? NotFound() : Ok(employee);
//        }

//        [HttpGet("employees/available")]
//        public async Task<IActionResult> GetAvailableEmployees()
//        {
//            var available = await _service.GetAvailableEmployeesAsync();
//            return Ok(available);
//        }

//        [HttpGet("projects")]
//        public async Task<IActionResult> GetAllProjects()
//        {
//            var projects = await _service.GetAllProjectsAsync();
//            return Ok(projects);
//        }

//        [HttpGet("projects/{projectId}/assignments")]
//        public async Task<IActionResult> GetProjectAssignments(string projectId)
//        {
//            var assignments = await _service.GetProjectAssignmentsAsync(projectId);
//            return Ok(assignments);
//        }

//        [HttpPost("assign")]
//        public async Task<IActionResult> AssignEmployee([FromBody] ProjectAssignmentDto dto)
//        {
//            var result = await _service.AssignEmployeeToProjectAsync(dto);
//            return result ? Ok("Employee assigned successfully") : BadRequest("Failed to assign employee");
//        }

//        [HttpDelete("unassign/{empId}/{projectId}")]
//        public async Task<IActionResult> RemoveAssignment(string empId, string projectId)
//        {
//            var result = await _service.RemoveEmployeeFromProjectAsync(empId, projectId);
//            return result ? Ok("Employee removed from project") : NotFound("Assignment not found");
//        }
//    }
//}
