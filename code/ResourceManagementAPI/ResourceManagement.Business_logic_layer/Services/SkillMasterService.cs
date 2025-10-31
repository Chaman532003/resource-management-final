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

        public SkillMasterService(ISkillMasterRepository skillMasterRepository)
        {
            _skillMasterRepository = skillMasterRepository;
       
        }

        public async Task<SkillMasterDto> AddSkill(SkillMasterDto skillDto)
        {
            var skill = _mapper.Map<SkillMaster>(skillDto);
            var added = await _skillMasterRepository.AddSkill(skill);
            return _mapper.Map<SkillMasterDto>(added);
        }

        public async Task<SkillMasterDto?> GetSkillByIdAsync(GenericArgument argument)
        {
            var skill = await _skillMasterRepository.GetSkillById(argument.argument);
            return skill == null ? null : _mapper.Map<SkillMasterDto>(skill);
        }

        public async Task<IEnumerable<SkillMasterDto>> GetAllSkills()
        {
            var skills = await _skillMasterRepository.GetAllSkills();
            return _mapper.Map<IEnumerable<SkillMasterDto>>(skills);
        }

        public async Task<SkillMasterDto> GetSkillById(GenericArgument argument)
        {
            var skill = await _skillMasterRepository.GetSkillById(argument.argument);
            return _mapper.Map<SkillMasterDto>(skill);
        }

       

        public async Task<bool> UpdateSkill(SkillMasterDto dto)
        {
            var existing = await _skillMasterRepository.GetSkillById(dto.SkillId);
            if (existing == null)
                return false;

            var entity = _mapper.Map<SkillMaster>(dto);
            var updated = await _skillMasterRepository.UpdateSkill(entity);
            return true;
        }

        public async Task<bool> DeleteSkill(GenericArgument argument)
        {
            return await _skillMasterRepository.DeleteSkill(argument.argument);
        }
    }
}
