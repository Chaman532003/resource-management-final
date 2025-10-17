using ResourceManagementAPI.Models;
using System;
using System.Collections.Generic;


namespace ResourceManagement.Data_Access_Layer.Models;

public class User
{
    public string UserId { get; set; }
    public string Username { get; set; }
    public string Password { get; set; }
    public string Email { get; set; }
    public string EmpId { get; set; }
    public string RoleId { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }

    // Navigation
    public Employee Employee { get; set; }
    public Role Role { get; set; }
}
