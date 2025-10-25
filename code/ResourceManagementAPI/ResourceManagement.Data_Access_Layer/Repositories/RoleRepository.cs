using Microsoft.EntityFrameworkCore;
using ResourceManagement.Data_Access_Layer.Interfaces;
using ResourceManagement.Data_Access_Layer.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ResourceManagement.Data_Access_Layer.Repositories
{
    internal class RoleRepository : IRoleRepository
    {
        private readonly ResourceManagementDbContext _context;

        public RoleRepository(ResourceManagementDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Role>> GetAllRoles()
        {
            return await _context.Roles.ToListAsync();
        }

        public async Task<Role> GetRoleById(string id)
        {
            return await _context.Roles.FindAsync(id);
        }

        public async Task<Role> AddRole(Role role)
        {
            await _context.Roles.AddAsync(role);
            await _context.SaveChangesAsync();
            return role;
        }

        public async Task<Role> UpdateRole(Role role)
        {
            var usr = await _context.Roles.FirstOrDefaultAsync(r => r.RoleId==role.RoleId);
            if (usr.RoleId == role.RoleId && usr != null)
            {
                _context.Roles.Update(role);
                await _context.SaveChangesAsync();
                return role;
            }
            return null;
        }

        public async Task<bool> DeleteRole(string id)
        {
            var role = await _context.Roles.FindAsync(id);
            if (role == null) return false;
            _context.Roles.Remove(role);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
