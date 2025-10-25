using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ResourceManagement.Business_logic_layer.Interfaces;
using ResourceManagement.Business_logic_layer.Services;
using ResourceManagement.Data_Access_Layer.Models;

namespace ResourceManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentController : ControllerBase
    {
        private readonly IDepartmentService _departmentService;

        public DepartmentController(IDepartmentService departmentService)
        {
            _departmentService = departmentService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllDepartments()
        {
            var departments = await _departmentService.GetAllDepartments();
            return Ok(departments);
        }

        [HttpGet("{id}")]

        public async Task<IActionResult> GetDepartmentById(string id)
        {
            var departments = await _departmentService.GetDepartmentById(id);
            return Ok(departments);
        }

        [HttpPost]

        public async Task<IActionResult> AddDepartment(Department department)
        {
            var departments = await _departmentService.AddDepartment(department);
            return Ok(departments);
        }

        [HttpPut("{id}")]

        public async Task<IActionResult> UpdateDepartment(string id, Department department)
        {
            var departments = await _departmentService.UpdateDepartment(id, department);
            return Ok(departments);
        }

        [HttpDelete("{id}")]

        public async Task<IActionResult> DeleteDepartment(string id)
        {
            var departments = await _departmentService.DeleteDepartment(id);
            return Ok(departments);
        }
}
}
