using System;
using System.Collections.Generic;

namespace ResourceManagement.Data_Access_Layer.Models;

public partial class EmployeeStatus
{
    public int Empid { get; set; }

    public string? Role { get; set; }

    public string? Salary { get; set; }

    public virtual Employee Emp { get; set; } = null!;
}
