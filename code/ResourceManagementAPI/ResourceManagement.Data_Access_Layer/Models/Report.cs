using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ResourceManagement.Data_Access_Layer.Models;

public partial class Report
{
    [Key]
    public string ReportId { get; set; }

    [Required]
    public string Type { get; set; }

    public DateOnly GeneratedAt { get; set; }

    public string? Link { get; set; }

    [ForeignKey("Role")]
    public string? GeneratedBy { get; set; }

    public virtual Role? GeneratedByNavigation { get; set; }
}
