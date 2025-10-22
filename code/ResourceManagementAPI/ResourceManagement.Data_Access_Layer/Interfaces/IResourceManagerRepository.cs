//using ResourceManagement.Data_Access_Layer.DTOs;
//using ResourceManagement.Data_Access_Layer.Models;

//namespace ResourceManagement.Data_Access_Layer.Interfaces
//{
//    public interface IResourceManagerRepository
//    {
//        // Employees
//        Task<IEnumerable<Employee>> GetAllEmployeesAsync();
//        Task<Employee?> GetEmployeeByIdAsync(string empId);
//        Task<IEnumerable<Employee>> GetAvailableEmployeesAsync();

//        // Projects & Assignments
//        Task<IEnumerable<Project>> GetAllProjectsAsync();
//        Task<IEnumerable<ProjectAssignment>> GetProjectAssignmentsAsync(string projectId);
//        Task<bool> AssignEmployeeToProjectAsync(ProjectAssignmentDto dto);
//        Task<bool> RemoveEmployeeFromProjectAsync(string empId, string projectId);


//    }
//}

