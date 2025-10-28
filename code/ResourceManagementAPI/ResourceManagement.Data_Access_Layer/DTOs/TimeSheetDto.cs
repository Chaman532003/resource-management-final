using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ResourceManagement.Data_Access_Layer.DTOs
{
    public class TimeSheetDto
    {
        public string? TimesheetId { get; set; }
        public string EmployeeId { get; set; } = null!;
        public string ProjectId { get; set; } = null!;
        public string? TaskId { get; set; }
        public DateOnly WorkDate { get; set; }
        public decimal? HoursWorked { get; set; }
        public string? Description { get; set; }
        public string? ApprovedBy { get; set; }
        public string? ApprovalStatus { get; set; }
        public DateTime? SubmittedAt { get; set; }
    }

    public class TimesheetRequest
    {
        public string TimesheetId { get; set; } = null!;
    }
}
