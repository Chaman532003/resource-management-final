using System;
using System.Collections.Generic;

namespace ResourceManagement.Data_Access_Layer.Models;

public partial class EmployeeSkill
{
    public string EmpSkillId { get; set; } = null!;

    public string EmployeeId { get; set; } = null!;

    public string SkillId { get; set; } = null!;

    public string? ProficiencyLevel { get; set; }

    public string? VerifiedBy { get; set; }

    public DateTime? VerifiedDate { get; set; }

    public byte[]? CertificationPdf { get; set; }

    public DateOnly? CertificationExpiry { get; set; }

    public virtual Employee Employee { get; set; } = null!;

    public virtual SkillMaster Skill { get; set; } = null!;

    public virtual Employee? VerifiedByNavigation { get; set; }
}
