using System;
using System.Collections.Generic;

namespace ResourceManagement.Data_Access_Layer.Models;

public partial class Employee
{
    public int Empid { get; set; }

    public string? Name { get; set; }

    public string? Dept { get; set; }

    public string? Location { get; set; }

    public DateOnly? CertificationExpiry { get; set; }

    public int? RoleId { get; set; }

    public string? Status { get; set; }

    public string? EmployeeStatus { get; set; }

    public virtual ICollection<Alert> Alerts { get; set; } = new List<Alert>();

    public virtual EmployeeStatus? EmployeeStatusNavigation { get; set; }

    public virtual ICollection<ProjectAssignment> ProjectAssignments { get; set; } = new List<ProjectAssignment>();

    public virtual ICollection<Project> Projects { get; set; } = new List<Project>();

    public virtual Role? Role { get; set; }

    public virtual User? User { get; set; }
}
