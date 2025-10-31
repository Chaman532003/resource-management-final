using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ResourceManagement.Data_Access_Layer.DTOs
{
    public class ProfilePhotoUploadDto
    {
        public string EmpId { get; set; }
        public byte[] PhotoData { get; set; }
    }
}
