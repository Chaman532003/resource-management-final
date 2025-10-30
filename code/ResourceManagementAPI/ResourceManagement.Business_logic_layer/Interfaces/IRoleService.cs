using ResourceManagement.Data_Access_Layer.DTOs;

namespace ResourceManagement.Business_logic_layer.Interfaces
{
    public interface IRoleService
    {
        Task<IEnumerable<RoleDTO>> GetAllRolesAsync();
        Task<RoleDTO?> GetRoleByIdAsync(string id);
        Task<RoleDTO?> AddRoleAsync(RoleDTO dto);
        Task<RoleDTO?> UpdateRoleAsync(RoleDTO dto);
        Task<bool> DeleteRoleAsync(string id);
    }
}
