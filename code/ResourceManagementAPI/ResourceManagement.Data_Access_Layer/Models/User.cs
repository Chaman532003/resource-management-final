using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ResourceManagement.Data_Access_Layer.Models;
public partial class User
{
    [Key]
    public string UserId { get; set; }
    [Required]
    public string Username { get; set; }

    [Required]
    [MaxLength(20)]
    public string Password { get; set; }

    [Required]
    public string Email { get; set; }

    [ForeignKey("Employee")]

    public string? Empid { get; set; }

    public virtual Employee Emp { get; set; } = null!;
}
