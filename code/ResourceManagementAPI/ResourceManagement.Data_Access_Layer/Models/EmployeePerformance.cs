using System;
using System.Collections.Generic;

namespace ResourceManagement.Data_Access_Layer.Models;

public class EmployeePerformance
{
    public string EmpPerfId { get; set; }
    public string EmployeeId { get; set; }
    public string Quarter { get; set; }
    public int Year { get; set; }
    public string EvaluatedBy { get; set; }
    public string CommToClient { get; set; }
    public string ProjectDelivery { get; set; }
    public string Teamwork { get; set; }
    public string Feedback { get; set; }
    public DateTime CreatedAt { get; set; }

    public Employee Employee { get; set; }
    public Employee EvaluatedByEmployee { get; set; }
}
