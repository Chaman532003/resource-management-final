using System;
using System.Collections.Generic;

namespace ResourceManagement.Data_Access_Layer.Models;
public partial class Task
{
    public string TaskId { get; set; } = null!;

    public string ProjectId { get; set; } = null!;

    public string AssignedTo { get; set; } = null!;

    public string AssignedBy { get; set; } = null!;

    public string Title { get; set; } = null!;

    public string? Description { get; set; }

    public string? Status { get; set; }

    public string? Priority { get; set; }

    public DateOnly? StartDate { get; set; }

    public DateOnly? DueDate { get; set; }

    public decimal? EstimatedHours { get; set; }

    public decimal? LoggedHours { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual Employee AssignedByNavigation { get; set; } = null!;

    public virtual Employee AssignedToNavigation { get; set; } = null!;

    public virtual Project Project { get; set; } = null!;

    public virtual ICollection<Timesheet> Timesheets { get; set; } = new List<Timesheet>();
}
