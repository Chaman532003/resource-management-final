using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ResourceManagement.Data_Access_Layer.Models;

public partial class Employee
{
    [Key]
    [MaxLength(20)]
    public string Empid { get; set; }
    [Required]
    [MaxLength(100)]

    public string Name { get; set; }

    [MaxLength(50)]

    public string Dept { get; set; }

    [MaxLength(200)]
    public string Address { get; set; }

    [Required]
    [MaxLength(50)]
    public string? Location { get; set; }

    //public byte[] EmpPhoto { get; set; }
    public DateOnly? CertificationExpiry { get; set; }

    [ForeignKey("Role")]
    public int? RoleId { get; set; }

    public string? Status { get; set; }

    public string? EmployeeStatus { get; set; }

    public virtual ICollection<Alert>? Alerts { get; set; } = new List<Alert>();

    public virtual EmployeeStatus? EmployeeStatusNavigation { get; set; }

    public virtual ResourceManager? ResourceManager { get; set; }

    public virtual Project? Project { get; set; }

    public virtual Role? Role { get; set; }

    public virtual User? User { get; set; }
}
