using System;
using System.Collections.Generic;

namespace ResourceManagement.Data_Access_Layer.Models;

public class Timesheet
{
    public string TimesheetId { get; set; }
    public string EmployeeId { get; set; }
    public string ProjectId { get; set; }
    public string TaskId { get; set; }
    public DateTime WorkDate { get; set; }
    public decimal HoursWorked { get; set; }
    public string Description { get; set; }
    public string ApprovedBy { get; set; }
    public string ApprovalStatus { get; set; }
    public DateTime SubmittedAt { get; set; }

    public Employee Employee { get; set; }
    public Project Project { get; set; }
    public Task Task { get; set; }
    public Employee ApprovedByEmployee { get; set; }
}
