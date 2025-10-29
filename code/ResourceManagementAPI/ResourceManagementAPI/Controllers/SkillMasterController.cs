using Microsoft.AspNetCore.Mvc;
using ResourceManagement.Business_logic_layer.Interfaces;
using ResourceManagement.Data_Access_Layer.DTOs;
using ResourceManagement.Data_Access_Layer.Models;
using AutoMapper;

namespace ResourceManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SkillMasterController : ControllerBase
    {
        private readonly ISkillMasterService _skillService;
        private readonly IMapper _mapper;

        public SkillMasterController(ISkillMasterService skillService, IMapper mapper)
        {
            _skillService = skillService;
            _mapper = mapper;
        }

        // GET: api/SkillMaster
        [HttpGet]
        public async Task<IActionResult> GetAllSkills()
        {
            var skills = await _skillService.GetAllSkills();
            var dtoList = _mapper.Map<IEnumerable<SkillMasterDto>>(skills);
            return Ok(dtoList);
        }

        // GET: api/SkillMaster/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetSkillById(GenericArgument arg)
        {
            var skill = await _skillService.GetSkillById(arg.argument);
            if (skill == null)
                return NotFound($"Skill with ID {arg.argument} not found.");

            var dto = _mapper.Map<SkillMasterDto>(skill);
            return Ok(dto);
        }

        // POST: api/SkillMaster
        [HttpPost]
        public async Task<IActionResult> AddSkill(SkillMasterDto skillDto)
        {
            if (skillDto == null)
                return BadRequest("Invalid skill data.");

            var skill = _mapper.Map<SkillMaster>(skillDto);
            var added = await _skillService.AddSkill(skill);
            var dto = _mapper.Map<SkillMasterDto>(added);
            return CreatedAtAction(nameof(GetSkillById), new { id = dto.SkillId }, dto);
        }

        // PUT: api/SkillMaster/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateSkill(GenericArgument arg, SkillMasterDto skillDto)
        {
            if (skillDto == null || arg.argument != skillDto.SkillId)
                return BadRequest("Skill ID mismatch.");

            var skill = _mapper.Map<SkillMaster>(skillDto);
            var updated = await _skillService.UpdateSkill(arg.argument, skill);

            if (updated == null)
                return NotFound($"Skill with ID {arg.argument} not found.");

            var dto = _mapper.Map<SkillMasterDto>(updated);
            return Ok(dto);
        }

        // DELETE: api/SkillMaster/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSkill(GenericArgument arg)
        {
            var deleted = await _skillService.DeleteSkill(arg.argument);
            if (!deleted)
                return NotFound($"Skill with ID {arg.argument} not found.");

            return Ok($"Skill with ID {arg.argument} deleted successfully.");
        }
    }
}
