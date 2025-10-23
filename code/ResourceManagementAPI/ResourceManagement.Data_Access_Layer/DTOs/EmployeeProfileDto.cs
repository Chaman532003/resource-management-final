namespace ResourceManagement.Data_Access_Layer.DTOs
{
    public class EmployeeProfileDto
    {
        public string EmpId { get; set; } = null!;
        public string Name { get; set; } = null!;
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? Location { get; set; }
        public string? State { get; set; }
        public string? Country { get; set; }
        public string? BankName { get; set; }
        public string? AccountNumber { get; set; }
        public string? Ifsccode { get; set; }
        public DateOnly? JoiningDate { get; set; }
        public string? DeptName { get; set; }
        public string? RoleName { get; set; }
    }
}