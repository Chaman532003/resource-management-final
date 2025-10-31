using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ResourceManagement.Data_Access_Layer.DTOs
{
    public class EmployeeProfileUpdateDto
    {
        public string EmpId { get; set; }
        public EmployeeProfileDto ProfileData { get; set; }
    }
}
