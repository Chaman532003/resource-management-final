using System;
using System.Collections.Generic;

namespace ResourceManagement.Data_Access_Layer.Models;

public partial class Alert
{
    public int AlertId { get; set; }

    public string? AlertType { get; set; }

    public int? EmployeeId { get; set; }

    public string? AlertMsg { get; set; }

    public bool? IsRead { get; set; }

    public DateOnly? CreatedAt { get; set; }

    public string? EmployeeEmpid { get; set; }

    public virtual Employee? EmployeeEmp { get; set; }
}
