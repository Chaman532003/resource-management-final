using System;
using System.Collections.Generic;

namespace ResourceManagement.Data_Access_Layer.Models;

public partial class Role
{
    public string RoleId { get; set; } = null!;

    public string OrgRole { get; set; } = null!;

    public virtual ICollection<Employee> Employees { get; set; } = new List<Employee>();

    public virtual Project? Project { get; set; }

    public virtual ICollection<Report> Reports { get; set; } = new List<Report>();

    public virtual ResourceManager? ResourceManager { get; set; }
}
