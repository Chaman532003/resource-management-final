using ResourceManagement.Data_Access_Layer.DTOs;

namespace ResourceManagement.Business_logic_layer.Interfaces
{
    public interface ISkillMasterService
    {
        Task<IEnumerable<SkillMasterDto>> GetAllSkillsAsync();
        Task<SkillMasterDto?> GetSkillByIdAsync(string id);
        Task<SkillMasterDto?> AddSkillAsync(SkillMasterDto dto);
        Task<SkillMasterDto?> UpdateSkillAsync(SkillMasterDto dto);
        Task<bool> DeleteSkillAsync(string id);
    }
}
