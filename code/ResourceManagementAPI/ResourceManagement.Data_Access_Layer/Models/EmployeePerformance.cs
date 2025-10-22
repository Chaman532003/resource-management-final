using System;
using System.Collections.Generic;

namespace ResourceManagement.Data_Access_Layer.Models;


public partial class EmployeePerformance
{
    public string EmpPerfId { get; set; } = null!;

    public string EmployeeId { get; set; } = null!;

    public string Quarter { get; set; } = null!;

    public int Year { get; set; }

    public string? EvaluatedBy { get; set; }

    public string? CommToClient { get; set; }

    public string? ProjectDelivery { get; set; }

    public string? Teamwork { get; set; }

    public string? Feedback { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual Employee Employee { get; set; } = null!;

    public virtual Employee? EvaluatedByNavigation { get; set; }
}
