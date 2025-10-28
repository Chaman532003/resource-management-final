using Microsoft.AspNetCore.Mvc;
using ResourceManagement.Business_logic_layer.Interfaces;
<<<<<<< HEAD
using ResourceManagement.Business_logic_layer.Services;
=======
using ResourceManagement.Data_Access_Layer.DTOs;
>>>>>>> 9d0d84f521c8c857604951b0dfc9a9b596534474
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

<<<<<<< HEAD
        public DepartmentController(IDepartmentService departmentService)
=======
        public DepartmentController(IDepartmentService departmentService, IMapper mapper)
>>>>>>> 9d0d84f521c8c857604951b0dfc9a9b596534474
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

        [HttpGet("{id}")]
        public async Task<IActionResult> GetDepartmentById(string id)
        {
            var department = await _departmentService.GetDepartmentById(id);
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

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateDepartment( DepartmentDTO departmentDto)
        {
            var department = _mapper.Map<Department>(departmentDto);
            var updated = await _departmentService.UpdateDepartment(department);
            var dto = _mapper.Map<DepartmentDTO>(updated);
            return Ok(dto);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDepartment(string id)
        {
            var deleted = await _departmentService.DeleteDepartment(id);
            return Ok(deleted);
        }
    }
}
