using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ResourceManagement.Data_Access_Layer.Models;

public partial class Role
{
    [Key]
    public string RoleId { get; set; }

    [Required]
    [MaxLength(50)]
    public string OrgRole { get; set; } = null!;

    public virtual ICollection<Employee>? Employees { get; set; } = new List<Employee>();

    public virtual ICollection<Report> Reports { get; set; } = new List<Report>();

    public virtual Project? Project { get; set; }
}
