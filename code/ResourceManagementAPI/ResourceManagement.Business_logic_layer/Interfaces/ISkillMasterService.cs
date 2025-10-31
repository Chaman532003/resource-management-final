using ResourceManagement.Data_Access_Layer.DTOs;

namespace ResourceManagement.Business_logic_layer.Interfaces
{
    public interface ISkillMasterService
    {

        Task<IEnumerable<SkillMasterDto>> GetAllSkills();
        Task<SkillMasterDto> GetSkillById(GenericArgument argument);
        Task<SkillMasterDto> AddSkill(SkillMasterDto skill);
        Task<bool> UpdateSkill(SkillMasterDto skill);
        Task<bool> DeleteSkill(GenericArgument argument);

    }
}
