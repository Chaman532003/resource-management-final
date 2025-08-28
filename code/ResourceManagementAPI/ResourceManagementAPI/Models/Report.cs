using System;
using System.Collections.Generic;

namespace ResourceManagementAPI.Models;

public partial class Report
{
    public int ReportId { get; set; }

    public string? Type { get; set; }

    public string? GeneratedBy { get; set; }

    public DateOnly? GeneratedAt { get; set; }

    public string? Link { get; set; }

    public virtual Role? GeneratedByNavigation { get; set; }
}
