using ResourceManagement.Data_Access_Layer.Models;

namespace ResourceManagement.Data_Access_Layer.Interfaces
{
    public interface IDepartmentRepository
    {
        Task<IEnumerable<Department>> GetAllDepartments();
        Task<Department> GetDepartmentById(string id);
        Task<Department> AddDepartment(Department department);
        Task<Department> UpdateDepartment(string id, Department department);
        Task<bool> DeleteDepartment(string id);
    }
}
