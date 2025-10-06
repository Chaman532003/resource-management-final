using System;
using System.Collections.Generic;

namespace ResourceManagement.Data_Access_Layer.Models;

public partial class EmployeeStatus
{
    public string EmpStatusId { get; set; } = null!;

    public string Role { get; set; } = null!;

    public string Email { get; set; } = null!;

    public long Salary { get; set; }

    public string? Status { get; set; }

    public string? Employeestatus { get; set; }

    public string? Empid { get; set; }

    public virtual Employee? Emp { get; set; }
}
