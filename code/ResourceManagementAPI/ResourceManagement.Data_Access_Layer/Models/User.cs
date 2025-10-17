using System;
using System.Collections.Generic;

namespace ResourceManagement.Data_Access_Layer.Models;

public partial class User
{
    public string UserId { get; set; } = null!;

    public string Username { get; set; } = null!;

    public string Password { get; set; } = null!;

    public string? Email { get; set; }

    public string EmpId { get; set; } = null!;

    public string RoleId { get; set; } = null!;

    public bool? IsActive { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual Employee Emp { get; set; } = null!;

    public virtual Role Role { get; set; } = null!;
}
