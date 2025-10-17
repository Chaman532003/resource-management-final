using System;
using System.Collections.Generic;

namespace ResourceManagement.Data_Access_Layer.Models;

public class Payroll
{
    public string PayrollId { get; set; }
    public string EmployeeId { get; set; }
    public DateTime PayPeriodStart { get; set; }
    public DateTime PayPeriodEnd { get; set; }
    public decimal BasicSalary { get; set; }
    public decimal Bonus { get; set; }
    public decimal Deductions { get; set; }
    public decimal NetPay { get; set; }
    public string ProcessedBy { get; set; }
    public DateTime ProcessedDate { get; set; }

    public Employee Employee { get; set; }
    public Employee ProcessedByEmployee { get; set; }
}
