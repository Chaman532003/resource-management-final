using ResourceManagement.Data_Access_Layer.DTOs;

namespace ResourceManagement.Business_logic_layer.Interfaces
{
    public interface IDepartmentService
    {
        Task<IEnumerable<DepartmentDTO>> GetAllDepartments();
        Task<DepartmentDTO> GetDepartmentById(string departmentId);
        Task<DepartmentDTO> AddDepartment(DepartmentDTO departmentDto);
        Task<DepartmentDTO> UpdateDepartment(DepartmentDTO departmentDto);
        Task<bool> DeleteDepartment(string departmentId);
    }
}
