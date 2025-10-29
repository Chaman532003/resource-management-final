using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ResourceManagement.Data_Access_Layer.DTOs
{
    public class AlertsDto
    {
        public string AlertId { get; set; } = null!;
        public string EmployeeId { get; set; } = null!;
        public string? AlertType { get; set; }
        public string? Message { get; set; }
        public bool? IsRead { get; set; }
        public DateTime? CreatedAt { get; set; }
    }
    public class AlertRequest
    {
        public string AlertId { get; set; } = null!;
    }
}
