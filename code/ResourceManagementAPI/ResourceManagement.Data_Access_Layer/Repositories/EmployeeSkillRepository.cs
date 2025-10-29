using Microsoft.EntityFrameworkCore;
using ResourceManagement.Data_Access_Layer.Interfaces;
using ResourceManagement.Data_Access_Layer.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ResourceManagement.Data_Access_Layer.Repositories
{
    internal class EmployeeSkillRepository : IEmployeeSkillRepository
    {
        private readonly ResourceManagementDbContext _context;

        public EmployeeSkillRepository(ResourceManagementDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<EmployeeSkill>> GetAllEmployeeSkills()
        {
            // Include related entities for richer data when needed
            return await _context.EmployeeSkills
                                 .Include(es => es.Employee)
                                 .Include(es => es.Skill)
                                 .Include(es => es.VerifiedByNavigation)
                                 .ToListAsync();
        }

        public async Task<EmployeeSkill> GetEmployeeSkillById(string empSkillId)
        {
            return await _context.EmployeeSkills
                                 .Include(es => es.Employee)
                                 .Include(es => es.Skill)
                                 .Include(es => es.VerifiedByNavigation)
                                 .FirstOrDefaultAsync(es => es.EmpSkillId == empSkillId);
        }

        public async Task<EmployeeSkill> AddEmployeeSkill(EmployeeSkill employeeSkill)
        {
            await _context.EmployeeSkills.AddAsync(employeeSkill);
            await _context.SaveChangesAsync();
            return employeeSkill;
        }

        public async Task<EmployeeSkill> UpdateEmployeeSkill(EmployeeSkill employeeSkill)
        {
            var existing = await _context.EmployeeSkills
                                         .FirstOrDefaultAsync(es => es.EmpSkillId == employeeSkill.EmpSkillId);

            if (existing != null)
            {
                _context.EmployeeSkills.Update(employeeSkill);
                await _context.SaveChangesAsync();
                return employeeSkill;
            }
            return null;
        }

        public async Task<bool> DeleteEmployeeSkill(string empSkillId)
        {
            var empSkill = await _context.EmployeeSkills.FindAsync(empSkillId);
            if (empSkill == null) return false;

            _context.EmployeeSkills.Remove(empSkill);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
