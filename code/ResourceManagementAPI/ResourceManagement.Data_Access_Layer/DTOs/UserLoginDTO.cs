namespace ResourceManagement.Data_Access_Layer.DTOs
{
    public class UserLoginDto
    {
        public string? Email { get; set; }
        public string? EmpId { get; set; }
        public string Password { get; set; } = null!;
    }
}
