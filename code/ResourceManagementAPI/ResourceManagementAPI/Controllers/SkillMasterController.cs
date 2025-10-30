using Microsoft.AspNetCore.Mvc;
using ResourceManagement.Business_logic_layer.Interfaces;
using ResourceManagement.Data_Access_Layer.DTOs;

namespace ResourceManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SkillMasterController : ControllerBase
    {
        private readonly ISkillMasterService _skillService;

        public SkillMasterController(ISkillMasterService skillService)
        {
            _skillService = skillService;
        }

        // GET: api/SkillMaster
        [HttpGet]
        public async Task<IActionResult> GetAllSkills()
        {
            var skills = await _skillService.GetAllSkills();
            return Ok(skills);
        }

        // GET: api/SkillMaster/{id}
        [HttpGet("skillmaster")]
        public async Task<IActionResult> GetSkillById(GenericArgument arg)
        {
            var skill = await _skillService.GetSkillById(arg.argument);
            if (skill == null)
                return NotFound($"Skill with ID {arg.argument} not found.");

            return Ok(skill);
        }

        // POST: api/SkillMaster
        [HttpPost]
        public async Task<IActionResult> AddSkill(SkillMasterDto skillDto)
        {
            if (skillDto == null)
                return BadRequest("Invalid skill data.");

            var added = await _skillService.AddSkill(skillDto);
            return CreatedAtAction(nameof(GetSkillById), new { id = added.SkillId }, added);
        }

        // PUT: api/SkillMaster/{id}
        [HttpPut("skillmaster")]
        public async Task<IActionResult> UpdateSkill(SkillMasterDto skillDto)
        {
            if (skillDto == null)
                return BadRequest("Skill ID mismatch.");

            var updated = await _skillService.UpdateSkill(skillDto);

            if (updated == null)
                return NotFound($"Skill with ID {skillDto.SkillId} not found.");

            return Ok(updated);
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
