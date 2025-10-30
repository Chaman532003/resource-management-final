using AutoMapper;
using ResourceManagement.Business_logic_layer.Interfaces;
using ResourceManagement.Data_Access_Layer.DTOs;
using ResourceManagement.Data_Access_Layer.Interfaces;
using ResourceManagement.Data_Access_Layer.Models;

namespace ResourceManagement.Business_logic_layer.Services
{
    public class SkillMasterService : ISkillMasterService
    {
        private readonly ISkillMasterRepository _skillMasterRepository;
        private readonly IMapper _mapper;

        public SkillMasterService(ISkillMasterRepository skillMasterRepository, IMapper mapper)
        {
            _skillMasterRepository = skillMasterRepository;
            _mapper = mapper;
        }

        public async Task<SkillMasterDto> AddSkill(SkillMasterDto skillDto)
        {
            var skill = _mapper.Map<SkillMaster>(skillDto);
            var added = await _skillMasterRepository.AddSkill(skill);
            return _mapper.Map<SkillMasterDto>(added);
        }

        public async Task<bool> DeleteSkill(string id)
        {
            return await _skillMasterRepository.DeleteSkill(id);
        }

        public async Task<IEnumerable<SkillMasterDto>> GetAllSkills()
        {
            var skills = await _skillMasterRepository.GetAllSkills();
            return _mapper.Map<IEnumerable<SkillMasterDto>>(skills);
        }

        public async Task<SkillMasterDto> GetSkillById(string id)
        {
            var skill = await _skillMasterRepository.GetSkillById(id);
            return _mapper.Map<SkillMasterDto>(skill);
        }

        public async Task<SkillMasterDto> UpdateSkill(SkillMasterDto skillDto)
        {
            var skill = _mapper.Map<SkillMaster>(skillDto);
            var updated = await _skillMasterRepository.UpdateSkill(skill);
            return _mapper.Map<SkillMasterDto>(updated);
        }
    }
}
