namespace ResourceManagement.Data_Access_Layer.DTOs
{
    public class DepartmentDTO
    {
        public string DeptId { get; set; } = null!;
        public string DeptName { get; set; } = null!;
        public string? Description { get; set; }
        public DateTime? CreatedAt { get; set; }

        public int EmployeeCount { get; set; }
        public int ProjectCount { get; set; }
    }
}
