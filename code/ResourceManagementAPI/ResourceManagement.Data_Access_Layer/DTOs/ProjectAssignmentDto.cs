using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ResourceManagement.Data_Access_Layer.DTOs
{
    public class ProjectAssignmentDto
    {
        public string EmployeeId { get; set; } = string.Empty;
        public string ProjectId { get; set; } = string.Empty;
        public string? RoleInProject { get; set; }
    }
}
