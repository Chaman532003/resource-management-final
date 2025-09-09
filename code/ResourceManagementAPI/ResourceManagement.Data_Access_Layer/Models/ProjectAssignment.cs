using System;
using System.Collections.Generic;

namespace ResourceManagement.Data_Access_Layer.Models;

public partial class ProjectAssignment
{
    public int ProjectId { get; set; }

    public int? EmployeeId { get; set; }

    public string? BillingStatus { get; set; }

    public DateOnly? AllocationDate { get; set; }

    public string? EmployeeBillingStatus { get; set; }

    public virtual Employee? Employee { get; set; }

    public virtual Project Project { get; set; } = null!;
}
