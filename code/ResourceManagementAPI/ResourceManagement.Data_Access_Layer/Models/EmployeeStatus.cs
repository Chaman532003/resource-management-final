using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ResourceManagement.Data_Access_Layer.Models;

public partial class EmployeeStatus
{
    [Key]
    public string EmpStatusId { get; set; }
    [Required]
    public string Role { get; set; }

    [Required]
    public string Email { get; set; }

    [Required]
    public long Salary { get; set; }

    public string? Status { get; set; }

    public string? Employeestatus { get; set; }

    [ForeignKey("Employee")]
    public string? Empid { get; set; }

    public virtual Employee Emp { get; set; } = null!;
}
