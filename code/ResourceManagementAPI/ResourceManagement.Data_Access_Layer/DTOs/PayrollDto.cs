namespace ResourceManagement.Data_Access_Layer.DTOs
{
    public class PayrollDto
    {
        public string PayrollId { get; set; } = null!;
        public string EmployeeId { get; set; } = null!;
        public DateOnly PayPeriodStart { get; set; }
        public DateOnly PayPeriodEnd { get; set; }
        public decimal? BasicSalary { get; set; }
        public decimal? Bonus { get; set; }
        public decimal? Deductions { get; set; }
        public decimal? NetPay { get; set; }
        public string? ProcessedBy { get; set; }
        public DateTime? ProcessedDate { get; set; }
        public string? EmployeeName { get; set; }
        public string? ProcessedByName { get; set; }
    }
}