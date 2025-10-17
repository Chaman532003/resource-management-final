using System;
using System.Collections.Generic;

namespace ResourceManagement.Data_Access_Layer.Models;

public class Task
{
    public string TaskId { get; set; }
    public string ProjectId { get; set; }
    public string AssignedTo { get; set; }
    public string AssignedBy { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public string Status { get; set; }
    public string Priority { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? DueDate { get; set; }
    public decimal? EstimatedHours { get; set; }
    public decimal? LoggedHours { get; set; }
    public DateTime CreatedAt { get; set; }

    public Project Project { get; set; }
    public Employee AssignedToEmployee { get; set; }
    public Employee AssignedByEmployee { get; set; }
}
