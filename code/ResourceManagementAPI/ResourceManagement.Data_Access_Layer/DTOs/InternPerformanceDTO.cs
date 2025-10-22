using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ResourceManagement.Data_Access_Layer.DTOs
{
    public class InternPerformanceDTO
    {
        public string PerfId { get; set; } = null!;
        public string InternId { get; set; } = null!;
        public string? InternName { get; set; }
        public string? EvaluatedBy { get; set; }
        public string? EvaluatorName { get; set; }
        public DateTime? EvaluationDate { get; set; }
        public decimal? TechnicalScore { get; set; }
        public string? CommToClient { get; set; }
        public decimal? AttendanceScore { get; set; }
        public decimal? OverallScore { get; set; }
        public string? Feedback { get; set; }
        public string? Recommendation { get; set; }
    }
}
