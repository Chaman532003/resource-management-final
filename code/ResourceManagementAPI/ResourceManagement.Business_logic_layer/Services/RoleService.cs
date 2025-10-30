using AutoMapper;
using ResourceManagement.Business_logic_layer.Interfaces;
using ResourceManagement.Data_Access_Layer.DTOs;
using ResourceManagement.Data_Access_Layer.Interfaces;
using ResourceManagement.Data_Access_Layer.Models;

namespace ResourceManagement.Business_logic_layer.Services
{
    public class RoleService : IRoleService
    {
        private readonly IRoleRepository _roleRepository;
        private readonly IMapper _mapper;

        public RoleService(IRoleRepository roleRepository, IMapper mapper)
        {
            _roleRepository = roleRepository;
            _mapper = mapper;
        }

        public RoleService(IRoleRepository roleRepository)
        {
            _roleRepository = roleRepository;
           
        }

        public async Task<RoleDTO> AddRole(RoleDTO roleDto)
        {
            var role = _mapper.Map<Role>(roleDto);
            var added = await _roleRepository.AddRole(role);
            return _mapper.Map<RoleDTO>(added);
        }

        public async Task<bool> DeleteRole(GenericArgument argument)
        {
            return await _roleRepository.DeleteRole(argument.argument);
        }

        public async Task<IEnumerable<RoleDTO>> GetAllRoles()
        {
            var roles = await _roleRepository.GetAllRoles();
            return _mapper.Map<IEnumerable<RoleDTO>>(roles);
        }

        public async Task<RoleDTO> GetRoleById(GenericArgument argument)
        {
            var role = await _roleRepository.GetRoleById(argument.argument);
            return _mapper.Map<RoleDTO>(role);
        }

        public async Task<RoleDTO> UpdateRole(RoleDTO roleDto)
        {
            var role = _mapper.Map<Role>(roleDto);
            var updated = await _roleRepository.UpdateRole(role);
            return _mapper.Map<RoleDTO>(updated);
        }
    }
}
