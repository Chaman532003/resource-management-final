using ResourceManagement.Data_Access_Layer.DTOs;

namespace ResourceManagement.Business_logic_layer.Interfaces
{
    public interface IRoleService
    {

        Task<IEnumerable<RoleDTO>> GetAllRoles();
        Task<RoleDTO> GetRoleById(GenericArgument argument);
        Task<RoleDTO> AddRole(RoleDTO role);
        Task<RoleDTO> UpdateRole(RoleDTO role);
        Task<bool> DeleteRole(GenericArgument argument);


    }
}
