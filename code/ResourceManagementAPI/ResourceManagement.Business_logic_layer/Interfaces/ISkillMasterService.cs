using ResourceManagement.Data_Access_Layer.DTOs;

namespace ResourceManagement.Business_logic_layer.Interfaces
{
    public interface ISkillMasterService
    {
        Task<IEnumerable<SkillMasterDto>> GetAllSkills();
        Task<SkillMasterDto> GetSkillById(string id);
        Task<SkillMasterDto> AddSkill(SkillMasterDto skill);
        Task<SkillMasterDto> UpdateSkill(SkillMasterDto skill);
        Task<bool> DeleteSkill(string id);
    }
}
