using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ResourceManagement.Data_Access_Layer.Models;

public partial class ResourceManager
{
    [ForeignKey("Employee")]
    public string? EmployeeId { get; set; }

    [Key]
    [ForeignKey("Role")]
    public string? ResourceManagerId { get; set; }

    [Required]
    public string BillingStatus { get; set; }

    [Required]
    public DateOnly AllocationDate { get; set; }

    public virtual ICollection<Employee>? Employees { get; set; }

    public virtual Role? Role { get; set; }

    public virtual ICollection<ProjectResource>? ProjectResource { get; set; }
}
