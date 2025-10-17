using System;
using System.Collections.Generic;

namespace ResourceManagement.Data_Access_Layer.Models;

public class InternPerformance
{
    public string PerfId { get; set; }
    public string InternId { get; set; }
    public DateTime EvaluationDate { get; set; }
    public string EvaluatedBy { get; set; }
    public decimal TechnicalScore { get; set; }
    public string CommToClient { get; set; }
    public decimal AttendanceScore { get; set; }
    public decimal OverallScore { get; set; }
    public string Feedback { get; set; }
    public string Recommendation { get; set; }

    public Employee Intern { get; set; }
    public Employee EvaluatedByEmployee { get; set; }
}
