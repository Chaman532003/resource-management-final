using Microsoft.EntityFrameworkCore;
using ResourceManagement.Data_Access_Layer.Interfaces;
using ResourceManagement.Data_Access_Layer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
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
        public async Task<User> GetUserById(string id)
        {
            return await _context.Users.FindAsync(id);
        }
        public async Task<User> AddUser(User user)
        {
            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();
            return user;
        }
        public async Task<User> UpdateUser(User user)
        {
            var usr = await _context.Users.FirstOrDefaultAsync(u=>u.UserId==user.UserId);
            if ( usr == null)
            {
                _context.Users.Update(user);
                await _context.SaveChangesAsync();
                return user;
            }
            return null;
        }
        public async Task<bool> DeleteUser(string id)
        {
            var usr = await _context.Users.FindAsync(id);
            if (usr == null) return false;
            _context.Users.Remove(usr);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
