using System;
using System.Collections.Generic;

namespace ResourceManagement.Data_Access_Layer.Models;

public partial class Payroll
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

    public virtual Employee Employee { get; set; } = null!;

    public virtual Employee? ProcessedByNavigation { get; set; }
}
