using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ResourceManagement.Data_Access_Layer.DTOs
{
    public class EmployeePerformanceDto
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
    }
    public class EmployeePerformanceRequest
    {
        public string EmpPerfId { get; set; } = null!;
    }
}
