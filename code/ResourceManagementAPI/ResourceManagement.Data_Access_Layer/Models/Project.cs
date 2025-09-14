using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ResourceManagement.Data_Access_Layer.Models;

public partial class Project
{
    [Key]
    public string ProjId { get; set; }

    [Required]
    [MaxLength(50)]
    public string? Name { get; set; }

    [Required]
    [MaxLength(50)]
    public string? Dept { get; set; }

    [ForeignKey("Role")]
    public string? ManagerId { get; set; }

    [Required]
    public string ProjectDuration { get; set; }

    public virtual Role? Manager { get; set; }

    public virtual ICollection<ProjectResource>? ProjectResource { get; set; }
}
