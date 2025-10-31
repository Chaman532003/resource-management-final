namespace ResourceManagement.Data_Access_Layer.DTOs
{
    public class RoleDTO
    {
        public string RoleId { get; set; } = null!;
        public string RoleName { get; set; } = null!;
        public string? Description { get; set; }

     
        public int EmployeeCount { get; set; }
        public int UserCount { get; set; }
    }
}
