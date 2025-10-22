using System;
using System.Collections.Generic;

namespace ResourceManagement.Data_Access_Layer.Models;

public partial class Project
{
    public string ProjId { get; set; } = null!;

    public string Name { get; set; } = null!;

    public string? DeptId { get; set; }

    public string? ManagerId { get; set; }

    public string? Description { get; set; }

    public DateOnly? StartDate { get; set; }

    public DateOnly? EndDate { get; set; }

    public string? Status { get; set; }

    public virtual Department? Dept { get; set; }

    public virtual Employee? Manager { get; set; }

    public virtual ICollection<ProjectAssignment> ProjectAssignments { get; set; } = new List<ProjectAssignment>();

    public virtual ICollection<Task> Tasks { get; set; } = new List<Task>();

    public virtual ICollection<Timesheet> Timesheets { get; set; } = new List<Timesheet>();
}
