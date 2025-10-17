using System;
using System.Collections.Generic;

namespace ResourceManagement.Data_Access_Layer.Models;

public partial class InternPerformance
{
    public string PerfId { get; set; } = null!;

    public string InternId { get; set; } = null!;

    public DateOnly? EvaluationDate { get; set; }

    public string? EvaluatedBy { get; set; }

    public decimal? TechnicalScore { get; set; }

    public string? CommToClient { get; set; }

    public decimal? AttendanceScore { get; set; }

    public decimal? OverallScore { get; set; }

    public string? Feedback { get; set; }

    public string? Recommendation { get; set; }

    public virtual Employee? EvaluatedByNavigation { get; set; }

    public virtual Employee Intern { get; set; } = null!;
}
