using AutoMapper;
using ResourceManagement.Business_logic_layer.Interfaces;
using ResourceManagement.Data_Access_Layer.DTOs;
using ResourceManagement.Data_Access_Layer.Interfaces;
using ResourceManagement.Data_Access_Layer.Models;

namespace ResourceManagement.Business_logic_layer.Services
{
    public class DepartmentService : IDepartmentService
    {
        private readonly IDepartmentRepository _departmentRepository;
        private readonly IMapper _mapper;

        public DepartmentService(IDepartmentRepository departmentRepository, IMapper mapper)
        {
            _departmentRepository = departmentRepository;
            _mapper = mapper;
        }

        public DepartmentService(IDepartmentRepository departmentRepository)
        {
            _departmentRepository = departmentRepository;
          
        }
        public async Task<IEnumerable<DepartmentDTO>> GetAllDepartments()
        {
            var departments = await _departmentRepository.GetAllDepartments();
            return _mapper.Map<IEnumerable<DepartmentDTO>>(departments);
        }

        public async Task<DepartmentDTO> GetDepartmentById(string departmentId)
        {
            var department = await _departmentRepository.GetDepartmentById(departmentId);
            return _mapper.Map<DepartmentDTO>(department);
        }

        public async Task<DepartmentDTO> AddDepartment(DepartmentDTO departmentDto)
        {
            var department = _mapper.Map<Department>(departmentDto);
            var added = await _departmentRepository.AddDepartment(department);
            return _mapper.Map<DepartmentDTO>(added);
        }

        public async Task<DepartmentDTO> UpdateDepartment(DepartmentDTO departmentDto)
        {
            var department = _mapper.Map<Department>(departmentDto);
            var updated = await _departmentRepository.UpdateDepartment(department);
            return _mapper.Map<DepartmentDTO>(updated);
        }

        public async Task<bool> DeleteDepartment(string departmentId)
        {
            return await _departmentRepository.DeleteDepartment(departmentId);
        }
    }
}
