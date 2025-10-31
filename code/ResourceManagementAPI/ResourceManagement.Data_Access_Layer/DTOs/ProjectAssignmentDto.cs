using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ResourceManagement.Data_Access_Layer.DTOs
{
    public class ProjectAssignmentDto
    {
        public string AssignmentId { get; set; } = null!;
        public string ProjectId { get; set; } = null!;
        public string EmployeeId { get; set; } = null!;
        public string? Status { get; set; }
        public DateOnly? AllocationDate { get; set; }
    }

    public class ProjectAssignmentRequest
    {
        public string AssignmentId { get; set; } = null!;
    }
}
