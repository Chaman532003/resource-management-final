using ResourceManagement.Data_Access_Layer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ResourceManagement.Data_Access_Layer.Interfaces
{
    internal interface IRoleRepository
    {
        Task<IEnumerable<Role>> GetAllRoles();
        Task<Role> GetRoleById(string id);
        Task<Role> AddRole(Role role);
        Task<Role> UpdateRole(string id, Role role);
        Task<bool> DeleteRole(string id);
    }
}
