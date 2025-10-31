using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ResourceManagement.Data_Access_Layer.DTOs
{
    public class HolidayDto
    {
        public string? HolidayId { get; set; } 
        public string? HolidayName { get; set; } 
        public DateOnly HolidayDate { get; set; }
        public string? Country { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? CreatedAt { get; set; }
    }
    public class HolidayRequest
    {
        public string HolidayId { get; set; } = null!;
    }
}
