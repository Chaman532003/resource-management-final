using System;
using System.Collections.Generic;

namespace ResourceManagement.Data_Access_Layer.Models;

public class Holiday
{
    public string HolidayId { get; set; }
    public string HolidayName { get; set; }
    public DateTime HolidayDate { get; set; }
    public string Country { get; set; }
    public string CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; }
}
