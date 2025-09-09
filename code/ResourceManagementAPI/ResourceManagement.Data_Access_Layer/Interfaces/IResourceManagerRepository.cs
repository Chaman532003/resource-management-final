using ResourceManagement.Data_Access_Layer.Models;

namespace ResourceManagement.Data_Access_Layer.Interfaces
{
    public interface IResourceManagerRepository
    {

        
        Task<IEnumerable<Employee>> GetAllEmployeesAsync();
        Task<Employee> GetEmployeeByIdAsync(int empId);
        Task DeleteEmployeeAsync(int empId);
        Task<IEnumerable<Employee>> GetEmployeesByDeptAsync(string dept);

       
        Task<IEnumerable<Project>> GetAllProjectsAsync();
        Task<Project> GetProjectByIdAsync(int projId);
        Task AddProjectAsync(Project project);
        Task UpdateProjectAsync(Project project);
        Task DeleteProjectAsync(int projId);
        Task<IEnumerable<Project>> GetProjectsByManagerAsync(int managerId);

        
        Task<IEnumerable<ProjectAssignment>> GetAssignmentsAsync();
        Task<ProjectAssignment> GetAssignmentAsync(int projectId, int employeeId);
        Task AssignEmployeeToProjectAsync(ProjectAssignment assignment);
        Task UpdateAssignmentAsync(ProjectAssignment assignment);
        Task RemoveEmployeeFromProjectAsync(int projectId, int employeeId);

        
        
    }
}

