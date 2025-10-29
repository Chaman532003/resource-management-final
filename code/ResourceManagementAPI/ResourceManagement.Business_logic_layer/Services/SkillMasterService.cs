using ResourceManagement.Business_logic_layer.Interfaces;
using ResourceManagement.Data_Access_Layer.Interfaces;
using ResourceManagement.Data_Access_Layer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ResourceManagement.Business_logic_layer.Services
{
    public class SkillMasterService : ISkillMasterService
    {
        private readonly ISkillMasterRepository _skillMasterRepository;

        public SkillMasterService(ISkillMasterRepository skillMasterRepository)
        {
            _skillMasterRepository = skillMasterRepository;
        }

        public async Task<SkillMaster> AddSkill(SkillMaster skill)
        {
            return await _skillMasterRepository.AddSkill(skill);
        }

        public async Task<bool> DeleteSkill(string id)
        {
            return await _skillMasterRepository.DeleteSkill(id);
        }

        public async Task<IEnumerable<SkillMaster>> GetAllSkills()
        {
            return await _skillMasterRepository.GetAllSkills();
        }

        public async Task<SkillMaster> GetSkillById(string id)
        {
            return await _skillMasterRepository.GetSkillById(id);
        }

        public async Task<SkillMaster> UpdateSkill(string id, SkillMaster skill)
        {
            return await _skillMasterRepository.UpdateSkill(id, skill);
        }
    }
}
