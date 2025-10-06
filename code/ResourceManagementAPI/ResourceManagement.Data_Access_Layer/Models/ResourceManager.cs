using System;
using System.Collections.Generic;

namespace ResourceManagement.Data_Access_Layer.Models;

public partial class ResourceManager
{
    public string ResourceManagerId { get; set; } = null!;

    public string? EmployeeId { get; set; }

    public string BillingStatus { get; set; } = null!;

    public DateOnly AllocationDate { get; set; }

    public virtual ICollection<Employee> Employees { get; set; } = new List<Employee>();

    public virtual Role ResourceManagerNavigation { get; set; } = null!;

    public virtual ICollection<Project> Projs { get; set; } = new List<Project>();
}
