using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ResourceManagement.Data_Access_Layer.DTOs
{
    public class EmployeeDocumentUploadDto
    {
        public string EmpId { get; set; }
        public string DocumentType { get; set; }
        public byte[] Document { get; set; }
    }
}
