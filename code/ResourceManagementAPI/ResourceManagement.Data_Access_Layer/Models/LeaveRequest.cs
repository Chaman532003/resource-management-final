using System;
using System.Collections.Generic;

namespace ResourceManagement.Data_Access_Layer.Models;

public class LeaveRequest
{
    public string LeaveId { get; set; }
    public string EmployeeId { get; set; }
    public string LeaveType { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public string Reason { get; set; }
    public string Status { get; set; }
    public string ApprovedBy { get; set; }
    public DateTime AppliedDate { get; set; }

    public Employee Employee { get; set; }
    public Employee ApprovedByEmployee { get; set; }
}
