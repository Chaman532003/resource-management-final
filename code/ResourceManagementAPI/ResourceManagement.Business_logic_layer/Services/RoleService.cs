using ResourceManagement.Business_logic_layer.Interfaces;
using ResourceManagement.Data_Access_Layer.Interfaces;
using ResourceManagement.Data_Access_Layer.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ResourceManagement.Business_logic_layer.Services
{
    public class RoleService : IRoleService
    {
        private readonly IRoleRepository _roleRepository;

        public RoleService(IRoleRepository roleRepository)
        {
            _roleRepository = roleRepository;
        }

        public async Task<Role> AddRole(Role role)
        {
            return await _roleRepository.AddRole(role);
        }

        public async Task<bool> DeleteRole(string id)
        {
            return await _roleRepository.DeleteRole(id);
        }

        public async Task<IEnumerable<Role>> GetAllRoles()
        {
            return await _roleRepository.GetAllRoles();
        }

        public async Task<Role> GetRoleById(string id)
        {
            return await _roleRepository.GetRoleById(id);
        }

        public async Task<Role> UpdateRole(string id, Role role)
        {
            return await _roleRepository.UpdateRole(id, role);
        }
    }
}
