using System;

namespace ResourceManagement.Data_Access_Layer.DTOs
{
    public class TaskDto
    {
        public string TaskId { get; set; } = null!;
        public string ProjectId { get; set; } = null!;
        public string AssignedTo { get; set; } = null!;
        public string AssignedBy { get; set; } = null!;
        public string Title { get; set; } = null!;
        public string? Description { get; set; }
        public string? Status { get; set; }
        public string? Priority { get; set; }
        public DateOnly? StartDate { get; set; }
        public DateOnly? DueDate { get; set; }
        public decimal? EstimatedHours { get; set; }
        public decimal? LoggedHours { get; set; }
        public DateTime? CreatedAt { get; set; }
    }

    public class TaskIdDto
    {
        public string TaskId { get; set; } = null!;
    }

    public class EmployeeTaskRequestDto
    {
        public string EmployeeId { get; set; } = null!;

        //// Optional fields for flexibility (you can add as needed)
        //public string? DepartmentId { get; set; }
        //public string? ProjectId { get; set; }
        //public string? Status { get; set; }
    }
}
