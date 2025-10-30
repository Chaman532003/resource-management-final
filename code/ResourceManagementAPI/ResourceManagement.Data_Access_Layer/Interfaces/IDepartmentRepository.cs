using ResourceManagement.Data_Access_Layer.DTOs;
using ResourceManagement.Data_Access_Layer.Models;

namespace ResourceManagement.Data_Access_Layer.Interfaces
{
    public interface IDepartmentRepository
    {
        Task<IEnumerable<Department>> GetAllDepartments();
        Task<Department> GetDepartmentById(string id);
        Task<Department> AddDepartment(Department department);
        Task<Department> UpdateDepartment(Department  department);
        Task<bool> DeleteDepartment(string id);
    }
}
