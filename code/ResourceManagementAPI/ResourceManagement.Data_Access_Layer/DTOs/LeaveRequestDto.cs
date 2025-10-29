namespace ResourceManagement.Data_Access_Layer.DTOs
{
    public class LeaveRequestDto
    {
        public string LeaveId { get; set; } = null!;
        public string EmployeeId { get; set; } = null!;
        public string? LeaveType { get; set; }
        public DateOnly? StartDate { get; set; }
        public DateOnly? EndDate { get; set; }
        public string? Reason { get; set; }
        public string? Status { get; set; }
        public string? ApprovedBy { get; set; }
        public DateTime? AppliedDate { get; set; }
        public string? EmployeeName { get; set; }
        public string? ApprovedByName { get; set; }
    }
}