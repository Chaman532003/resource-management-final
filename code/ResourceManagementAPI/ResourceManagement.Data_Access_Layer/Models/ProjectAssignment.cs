using System;
using System.Collections.Generic;

namespace ResourceManagement.Data_Access_Layer.Models;

public partial class ProjectAssignment
{
    public string AssignmentId { get; set; } = null!;

    public string ProjectId { get; set; } = null!;

    public string EmployeeId { get; set; } = null!;

    public string? Status { get; set; }

    public DateOnly? AllocationDate { get; set; }

    public virtual Employee Employee { get; set; } = null!;

    public virtual Project Project { get; set; } = null!;
}
