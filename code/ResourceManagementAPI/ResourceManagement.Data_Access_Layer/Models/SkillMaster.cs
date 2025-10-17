using System;
using System.Collections.Generic;

namespace ResourceManagementAPI.Models;

public partial class SkillMaster
{
    public string SkillId { get; set; } = null!;

    public string SkillName { get; set; } = null!;

    public string? Category { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual ICollection<EmployeeSkill> EmployeeSkills { get; set; } = new List<EmployeeSkill>();
}
