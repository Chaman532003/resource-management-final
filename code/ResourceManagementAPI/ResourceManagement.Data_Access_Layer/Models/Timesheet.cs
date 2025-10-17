using System;
using System.Collections.Generic;

namespace ResourceManagement.Data_Access_Layer.Models;

public partial class Timesheet
{
    public string TimesheetId { get; set; } = null!;

    public string EmployeeId { get; set; } = null!;

    public string ProjectId { get; set; } = null!;

    public string? TaskId { get; set; }

    public DateOnly WorkDate { get; set; }

    public decimal? HoursWorked { get; set; }

    public string? Description { get; set; }

    public string? ApprovedBy { get; set; }

    public string? ApprovalStatus { get; set; }

    public DateTime? SubmittedAt { get; set; }

    public virtual Employee? ApprovedByNavigation { get; set; }

    public virtual Employee Employee { get; set; } = null!;

    public virtual Project Project { get; set; } = null!;

    public virtual Task? Task { get; set; }
}
