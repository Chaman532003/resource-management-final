using System;
using System.Collections.Generic;

namespace ResourceManagement.Data_Access_Layer.Models;

public partial class Project
{
    public int ProjId { get; set; }

    public string? Name { get; set; }

    public string? Dept { get; set; }

    public int? ManagerId { get; set; }

    public int? ProjectDuration { get; set; }

    public virtual Employee? Manager { get; set; }

    public virtual ProjectAssignment? ProjectAssignment { get; set; }
}
