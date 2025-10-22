//using ResourceManagement.Business_logic_layer.Interfaces;
//using ResourceManagement.Data_Access_Layer.DTOs;
//using ResourceManagement.Data_Access_Layer.Interfaces;
//using ResourceManagement.Data_Access_Layer.Models;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace ResourceManagement.Business_logic_layer.Services
//{
//    public class ResourceManagerService : IResourceManagerService
//    {
//        private readonly IResourceManagerRepository _repository;

//        public ResourceManagerService(IResourceManagerRepository repository)
//        {
//            _repository = repository;
//        }

//        public async Task<IEnumerable<Employee>> GetAllEmployeesAsync()
//        {
//            return await _repository.GetAllEmployeesAsync();
//        }
        
//        public async Task<Employee?> GetEmployeeByIdAsync(string empId)
//        {
//            return await _repository.GetEmployeeByIdAsync(empId);
//        }
//        public async Task<IEnumerable<Employee>> GetAvailableEmployeesAsync()
//        {
//            return await _repository.GetAvailableEmployeesAsync();
//        }
//        public async Task<IEnumerable<Project>> GetAllProjectsAsync()
//        {
//            return await _repository.GetAllProjectsAsync();
//        }
//        public async Task<IEnumerable<ProjectAssignment>> GetProjectAssignmentsAsync(string projectId)
//        {
//            return await _repository.GetProjectAssignmentsAsync(projectId);
//        }
//        public async Task<bool> AssignEmployeeToProjectAsync(ProjectAssignmentDto dto)
//        {
//            return await _repository.AssignEmployeeToProjectAsync(dto);
//        }
//        public async Task<bool> RemoveEmployeeFromProjectAsync(string empId, string projectId)
//        {
//            return await _repository.RemoveEmployeeFromProjectAsync(empId, projectId);
//        }
//    }
//}
