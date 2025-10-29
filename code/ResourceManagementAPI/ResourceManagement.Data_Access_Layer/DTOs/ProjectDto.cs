using System;

namespace ResourceManagement.Data_Access_Layer.DTOs
{
    public class ProjectDto
    {
        public string ProjId { get; set; } = null!;
        public string Name { get; set; } = null!;
        public string? DeptName { get; set; }
        public string? ManagerName { get; set; }
        public string? Description { get; set; }
        public DateOnly? StartDate { get; set; }
        public DateOnly? EndDate { get; set; }
        public string? Status { get; set; }
    }

    public class ProjectIdDto
    {
        public string ProjId { get; set; } = null!;
    }
}
