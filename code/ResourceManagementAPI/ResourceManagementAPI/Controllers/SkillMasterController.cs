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

        [HttpGet("get-all")]
        public async Task<IActionResult> GetAllSkills()
        {
            var skills = await _skillService.GetAllSkills();

            return Ok(skills);
        }

        [HttpGet("get-by-id")]
        public async Task<IActionResult> GetSkillById([FromBody]    GenericArgument argument)
        {
            if (string.IsNullOrEmpty(argument.argument))
                return BadRequest("Skill ID is required.");

            var skill = await _skillService.GetSkillById(argument);
            if (skill == null)
                return NotFound($"Skill with ID {argument.argument} not found.");

            return Ok(skill);
        }

        [HttpPost("add")]
        public async Task<IActionResult> AddSkill([FromBody] SkillMasterDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);


            var added = await _skillService.AddSkill(dto);
            return CreatedAtAction(nameof(GetSkillById), new { id = added.SkillId }, added);
        }

        [HttpPut("update")]
        public async Task<IActionResult> UpdateSkill([FromBody] SkillMasterDto dto)
        {
            if (dto == null || string.IsNullOrEmpty(dto.SkillId))
                return BadRequest("Skill ID is required.");

            var updated = await _skillService.UpdateSkill(dto);

            if (updated == null)
                return NotFound($"Skill with ID {dto.SkillId} not found.");

            return Ok(updated);

        }

        [HttpDelete("delete")]
        public async Task<IActionResult> DeleteSkill([FromBody] GenericArgument argument)
        {
            if (string.IsNullOrEmpty(argument.argument))
                return BadRequest("Skill ID is required.");

            var deleted = await _skillService.DeleteSkill(argument);
            return deleted
                ? Ok($"Skill with ID {argument.argument} deleted successfully.")
                : NotFound($"Skill with ID {argument.argument} not found.");
        }
    }
}
