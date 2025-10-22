namespace ResourceManagement.Data_Access_Layer.DTOs
{
    public class SkillDto
    {
        public string EmpSkillId { get; set; } = null!;
        public string SkillName { get; set; } = null!;
        public string? Category { get; set; }
        public string? ProficiencyLevel { get; set; }
        public DateTime? VerifiedDate { get; set; }
        public string? VerifiedBy { get; set; }
        public bool HasCertification { get; set; }
    }
}