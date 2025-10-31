using Microsoft.EntityFrameworkCore;
using ResourceManagement.Data_Access_Layer.Interfaces;
using ResourceManagement.Data_Access_Layer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ResourceManagement.Data_Access_Layer.Repositories
{
    internal class DepartmentRepository : IDepartmentRepository
    {
        private readonly ResourceManagementDbContext _context;

        public DepartmentRepository(ResourceManagementDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<Department>> GetAllDepartments()
        {
            return await _context.Departments.ToListAsync();
        }
        public async Task<Department> GetDepartmentById(string id)
        {
            return await _context.Departments.FindAsync(id);
        }
        public async Task<Department> AddDepartment(Department department)
        {
            await _context.Departments.AddAsync(department);
            await _context.SaveChangesAsync();
            return department;
        }
        public async Task<Department> UpdateDepartment(Department department)
        {
            var usr = await _context.Departments.FirstOrDefaultAsync(d=>d.DeptId==department.DeptId);
            if (usr != null)
            {
                _context.Departments.Update(department);
                await _context.SaveChangesAsync();
                return department;
            }
            return null;
        }
        public async Task<bool> DeleteDepartment(string id)
        {
            var department = await _context.Departments.FindAsync(id);
            if (department == null) return false;
            _context.Departments.Remove(department);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
