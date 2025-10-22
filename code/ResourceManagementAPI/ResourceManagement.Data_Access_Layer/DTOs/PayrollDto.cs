namespace ResourceManagement.Data_Access_Layer.DTOs
{
    public class PayrollDto
    {
        public string PayrollId { get; set; } = null!;
        public string EmployeeId { get; set; } = null!;
        public int PayrollMonth { get; set; }
        public int PayrollYear { get; set; }
        public decimal BasicSalary { get; set; }
        public decimal Bonus { get; set; }
        public decimal Deductions { get; set; }
        public decimal NetPay { get; set; }
        public DateTime ProcessedDate { get; set; }
    }
}