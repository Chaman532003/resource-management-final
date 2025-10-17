using ResourceManagement.Data_Access_Layer.Models;
using System;
using System.Collections.Generic;

namespace ResourceManagement.Data_Access_Layer.Models;

public class Alert
{
    public string AlertId { get; set; }
    public string EmployeeId { get; set; }
    public string AlertType { get; set; }
    public string Message { get; set; }
    public bool IsRead { get; set; }
    public DateTime CreatedAt { get; set; }

    public Employee Employee { get; set; }
}
