using System;
using System.Collections.Generic;

namespace ResourceManagement.Data_Access_Layer.Models;

public partial class Report
{
    public string ReportId { get; set; } = null!;

    public string Type { get; set; } = null!;

    public DateOnly GeneratedAt { get; set; }

    public string? Link { get; set; }

    public string? GeneratedBy { get; set; }

    public string? GeneratedByNavigationRoleId { get; set; }

    public virtual Role? GeneratedByNavigationRole { get; set; }
}
