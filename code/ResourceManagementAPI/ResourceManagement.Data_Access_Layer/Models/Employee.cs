using System;
using System.Collections.Generic;

namespace ResourceManagement.Data_Access_Layer.Models;

public partial class Employee
{
    public string Empid { get; set; } = null!;

    public string Name { get; set; } = null!;

    public string Dept { get; set; } = null!;

    public string Address { get; set; } = null!;

    public string Location { get; set; } = null!;

    public DateOnly? CertificationExpiry { get; set; }

    public string? RoleId { get; set; }

    public string? ResourceManagerId { get; set; }

    public string? ProjectProjId { get; set; }

    public virtual ICollection<Alert> Alerts { get; set; } = new List<Alert>();

    public virtual EmployeeStatus? EmployeeStatus { get; set; }

    public virtual Project? ProjectProj { get; set; }

    public virtual ResourceManager? ResourceManager { get; set; }

    public virtual Role? Role { get; set; }

    public virtual User? User { get; set; }
}
