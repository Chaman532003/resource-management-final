using ResourceManagement.Data_Access_Layer.Models;
using System;
using System.Collections.Generic;

namespace ResourceManagement.Data_Access_Layer.Models;

public class Role
{
    public string RoleId { get; set; }
    public string RoleName { get; set; }
    public string Description { get; set; }

    // Navigation
    public ICollection<Employee> Employees { get; set; }
    public ICollection<User> Users { get; set; }
}
