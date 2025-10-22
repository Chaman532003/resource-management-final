using System;
using System.Collections.Generic;

namespace ResourceManagement.Data_Access_Layer.Models;

public partial class Holiday
{
    public string HolidayId { get; set; } = null!;

    public string HolidayName { get; set; } = null!;

    public DateOnly HolidayDate { get; set; }

    public string? Country { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedAt { get; set; }
}
