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
            var skills = await _skillService.GetAllSkillsAsync();
            return Ok(skills);
        }

        [HttpGet("get-by-id")]
        public async Task<IActionResult> GetSkillById([FromBody] string id)
        {
            if (string.IsNullOrEmpty(id))
                return BadRequest("Skill ID is required.");

            var skill = await _skillService.GetSkillByIdAsync(id);
            if (skill == null)
                return NotFound($"Skill with ID {id} not found.");

            return Ok(skill);
        }

        [HttpPost("add")]
        public async Task<IActionResult> AddSkill([FromBody] SkillMasterDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var added = await _skillService.AddSkillAsync(dto);
            return Ok(added);
        }

        [HttpPut("update")]
        public async Task<IActionResult> UpdateSkill([FromBody] SkillMasterDto dto)
        {
            if (dto == null || string.IsNullOrEmpty(dto.SkillId))
                return BadRequest("Skill ID is required.");

            var updated = await _skillService.UpdateSkillAsync(dto);
            return updated == null
                ? NotFound($"Skill with ID {dto.SkillId} not found.")
                : Ok(updated);
        }

        [HttpDelete("delete")]
        public async Task<IActionResult> DeleteSkill([FromBody] string id)
        {
            if (string.IsNullOrEmpty(id))
                return BadRequest("Skill ID is required.");

            var deleted = await _skillService.DeleteSkillAsync(id);
            return deleted
                ? Ok($"Skill with ID {id} deleted successfully.")
                : NotFound($"Skill with ID {id} not found.");
        }
    }
}
