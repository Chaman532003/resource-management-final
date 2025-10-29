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
    internal class SkillMasterRepository : ISkillMasterRepository
    {
        private readonly ResourceManagementDbContext _context;

        public SkillMasterRepository(ResourceManagementDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<SkillMaster>> GetAllSkills()
        {
            return await _context.SkillMasters.ToListAsync();
        }

        public async Task<SkillMaster> GetSkillById(string id)
        {
            return await _context.SkillMasters.FindAsync(id);
        }

        public async Task<SkillMaster> AddSkill(SkillMaster skill)
        {
            await _context.SkillMasters.AddAsync(skill);
            await _context.SaveChangesAsync();
            return skill;
        }

        public async Task<SkillMaster> UpdateSkill(SkillMaster skill)
        {
            var existingSkill = await _context.SkillMasters.FirstOrDefaultAsync(s=>s.SkillId == skill.SkillId);
            if (existingSkill == null)
            {
                return null;
            }

            // Update only the necessary fields
            existingSkill.SkillName = skill.SkillName;
            existingSkill.Category = skill.Category;
            existingSkill.CreatedAt = skill.CreatedAt;

            _context.SkillMasters.Update(existingSkill);
            await _context.SaveChangesAsync();
            return existingSkill;
        }

        public async Task<bool> DeleteSkill(string id)
        {
            var skill = await _context.SkillMasters.FindAsync(id);
            if (skill == null) return false;

            _context.SkillMasters.Remove(skill);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
