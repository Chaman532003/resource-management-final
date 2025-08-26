using System;
using System.Collections.Generic;

namespace ResourceManagementAPI.Models;

public partial class User
{
    public string? Username { get; set; }

    public string? Password { get; set; }

    public string? Email { get; set; }

    public int Empid { get; set; }

    public virtual Employee Emp { get; set; } = null!;
}
