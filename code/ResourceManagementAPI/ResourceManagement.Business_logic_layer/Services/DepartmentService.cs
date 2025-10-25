using ResourceManagement.Business_logic_layer.Interfaces;
using ResourceManagement.Data_Access_Layer.Interfaces;
using ResourceManagement.Data_Access_Layer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ResourceManagement.Business_logic_layer.Services
{
    internal class DepartmentService : IDepartmentService
    {
        private readonly IDepartmentRepository _departmentRepository;

        public DepartmentService(IDepartmentRepository departmentRepository)
        {
            _departmentRepository = departmentRepository;
        }

        public async Task<Department> AddDepartment(Department department)
        {
            return await _departmentRepository.AddDepartment(department);

        }

        public async Task<bool> DeleteDepartment(string id)
        {
            return await _departmentRepository.DeleteDepartment(id);
        }

        public async Task<IEnumerable<Department>> GetAllDepartments()
        {
            return await _departmentRepository.GetAllDepartments();
        }

        public async Task<Department> GetDepartmentById(string id)
        {
            return await _departmentRepository.GetDepartmentById(id);
        }

        public async Task<Department> UpdateDepartment(string id, Department department)
        {
            return await _departmentRepository.UpdateDepartment(id, department);
        } 
}
}
