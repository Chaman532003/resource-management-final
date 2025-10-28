using System;

namespace ResourceManagement.Data_Access_Layer.DTOs
{
    public class EmployeeSkillDto
    {
        public string EmpSkillId { get; set; } = null!;

        public string EmployeeId { get; set; } = null!;

        public string SkillId { get; set; } = null!;

        public string? ProficiencyLevel { get; set; }

        public string? VerifiedBy { get; set; }

        public DateTime? VerifiedDate { get; set; }

        public byte[]? CertificationPdf { get; set; }

        public DateOnly? CertificationExpiry { get; set; }

        // Optional — include descriptive fields for easier front-end display
        public string? EmployeeName { get; set; }

        public string? SkillName { get; set; }

        public string? VerifiedByName { get; set; }
    }
}
