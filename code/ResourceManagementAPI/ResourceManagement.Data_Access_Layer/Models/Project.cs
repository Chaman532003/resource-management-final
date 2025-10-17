using ResourceManagement.Data_Access_Layer.Models;
using System;
using System.Collections.Generic;

namespace ResourceManagement.Data_Access_Layer.Models;

public class Project
{
    public string ProjId { get; set; }
    public string Name { get; set; }
    public string DeptId { get; set; }
    public string ManagerId { get; set; }
    public string Description { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public string Status { get; set; }

    public Department Department { get; set; }
    public Employee Manager { get; set; }

    public ICollection<ProjectAssignment> ProjectAssignments { get; set; }
    public ICollection<Task> Tasks { get; set; }
    public ICollection<Timesheet> Timesheets { get; set; }
}
