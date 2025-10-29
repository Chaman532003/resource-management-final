using ResourceManagement.Data_Access_Layer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ResourceManagement.Data_Access_Layer.Interfaces
{
    public interface ISkillMasterRepository
    {
        Task<IEnumerable<SkillMaster>> GetAllSkills();
        Task<SkillMaster> GetSkillById(string id);
        Task<SkillMaster> AddSkill(SkillMaster skill);
        Task<SkillMaster> UpdateSkill(string id, SkillMaster skill);
        Task<bool> DeleteSkill(string id);
    }
}
