using Microsoft.EntityFrameworkCore;
using ResourceManagement.Data_Access_Layer.Interfaces;
using ResourceManagement.Data_Access_Layer.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ResourceManagement.Data_Access_Layer.Repositories
{
    public class LoginRepository : ILoginRepository
    {
        private readonly ResourceManagementDbContext _context;

        public LoginRepository(ResourceManagementDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<User>> GetAllUsers()
        {
            return await _context.Users.ToListAsync();
        }

        public async Task<User?> GetUserById(string id)
        {
            return await _context.Users.FindAsync(id);
        }

    
        public async Task<User?> GetUserByEmpIdAsync(string empId)
        {
            return await _context.Users
                .FirstOrDefaultAsync(u => u.EmpId == empId && u.IsActive == true);
        }

        public async Task<User> AddUser(User user)
        {
            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();
            return user;
        }

        public async Task<User?> UpdateUser(User user)
        {
            var existingUser = await _context.Users.FirstOrDefaultAsync(u => u.UserId == user.UserId);
            if (existingUser == null)
                return null;

            // Update relevant fields
            existingUser.Username = user.Username;
            existingUser.Password = user.Password;
            existingUser.Email = user.Email;
            existingUser.RoleId = user.RoleId;
            existingUser.IsActive = user.IsActive;

            await _context.SaveChangesAsync();
            return existingUser;
        }

        public async Task<bool> DeleteUser(string id)
        {
            var usr = await _context.Users.FindAsync(id);
            if (usr == null)
                return false;

            _context.Users.Remove(usr);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
