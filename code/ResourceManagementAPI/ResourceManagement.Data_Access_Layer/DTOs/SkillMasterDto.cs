using System;

namespace ResourceManagement.Data_Access_Layer.DTOs
{
    public class SkillMasterDto
    {
        public string SkillId { get; set; } = null!;
        public string SkillName { get; set; } = null!;
        public string? Category { get; set; }
        public DateTime? CreatedAt { get; set; }
    }
}
