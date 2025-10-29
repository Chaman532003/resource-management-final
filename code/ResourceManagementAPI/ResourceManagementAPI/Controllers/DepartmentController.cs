using Microsoft.AspNetCore.Mvc;
using ResourceManagement.Business_logic_layer.Interfaces;
using ResourceManagement.Business_logic_layer.Services;
using ResourceManagement.Data_Access_Layer.DTOs;
using ResourceManagement.Data_Access_Layer.Models;
using AutoMapper;

namespace ResourceManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentController : ControllerBase
    {
        private readonly IDepartmentService _departmentService;
        private readonly IMapper _mapper;

        public DepartmentController(IDepartmentService departmentService, IMapper mapper)
        {
            _departmentService = departmentService;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllDepartments()
        {
            var departments = await _departmentService.GetAllDepartments();
            var dtoList = _mapper.Map<IEnumerable<DepartmentDTO>>(departments);
            return Ok(dtoList);
        }

        [HttpGet("department")]
        public async Task<IActionResult> GetDepartmentById(GenericArgument arg)
        {
            var department = await _departmentService.GetDepartmentById(arg.argument);
            var dto = _mapper.Map<DepartmentDTO>(department);
            return Ok(dto);
        }

        [HttpPost]
        public async Task<IActionResult> AddDepartment(DepartmentDTO departmentDto)
        {
            var department = _mapper.Map<Department>(departmentDto);
            var added = await _departmentService.AddDepartment(department);
            var dto = _mapper.Map<DepartmentDTO>(added);
            return Ok(dto);
        }

        [HttpPut("department")]
        public async Task<IActionResult> UpdateDepartment( DepartmentDTO departmentDto)
        {
            var department = _mapper.Map<Department>(departmentDto);
            var updated = await _departmentService.UpdateDepartment(department);
            var dto = _mapper.Map<DepartmentDTO>(updated);
            return Ok(dto);
        }

        [HttpDelete("department")]
        public async Task<IActionResult> DeleteDepartment(GenericArgument arg)
        {
            var deleted = await _departmentService.DeleteDepartment(arg.argument);
            return Ok(deleted);
        }
    }
}
