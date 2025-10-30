using AutoMapper;
using ResourceManagement.Business_logic_layer.Interfaces;
using ResourceManagement.Data_Access_Layer.DTOs;
using ResourceManagement.Data_Access_Layer.Interfaces;
using ResourceManagement.Data_Access_Layer.Models;

namespace ResourceManagement.Business_logic_layer.Services
{
    public class SkillMasterService : ISkillMasterService
    {
        private readonly ISkillMasterRepository _skillRepository;
        private readonly IMapper _mapper;

        public SkillMasterService(ISkillMasterRepository skillRepository, IMapper mapper)
        {
            _skillRepository = skillRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<SkillMasterDto>> GetAllSkillsAsync()
        {
            var skills = await _skillRepository.GetAllSkills();
            return _mapper.Map<IEnumerable<SkillMasterDto>>(skills);
        }

        public async Task<SkillMasterDto?> GetSkillByIdAsync(string id)
        {
            var skill = await _skillRepository.GetSkillById(id);
            return skill == null ? null : _mapper.Map<SkillMasterDto>(skill);
        }

        public async Task<SkillMasterDto?> AddSkillAsync(SkillMasterDto dto)
        {
            var entity = _mapper.Map<SkillMaster>(dto);
            var added = await _skillRepository.AddSkill(entity);
            return _mapper.Map<SkillMasterDto>(added);
        }

        public async Task<SkillMasterDto?> UpdateSkillAsync(SkillMasterDto dto)
        {
            var existing = await _skillRepository.GetSkillById(dto.SkillId);
            if (existing == null)
                return null;

            var entity = _mapper.Map<SkillMaster>(dto);
            var updated = await _skillRepository.UpdateSkill(entity);
            return _mapper.Map<SkillMasterDto>(updated);
        }

        public async Task<bool> DeleteSkillAsync(string id)
        {
            return await _skillRepository.DeleteSkill(id);
        }
    }
}
