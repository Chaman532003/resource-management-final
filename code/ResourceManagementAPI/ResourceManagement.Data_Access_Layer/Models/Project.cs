using System;
using System.Collections.Generic;

namespace ResourceManagement.Data_Access_Layer.Models;

public partial class Project
{
    public string ProjId { get; set; } = null!;

    public string Name { get; set; } = null!;

    public string Dept { get; set; } = null!;

    public string? ManagerId { get; set; }

    public string ProjectDuration { get; set; } = null!;

    public virtual ICollection<Employee> Employees { get; set; } = new List<Employee>();

    public virtual Role? Manager { get; set; }

    public virtual ICollection<ResourceManager> ResourceManagers { get; set; } = new List<ResourceManager>();
}
