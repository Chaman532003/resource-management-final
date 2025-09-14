using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ResourceManagement.Data_Access_Layer.Models
{
    public class ProjectResource
    {
        [ForeignKey("Project")]
        public string ProjId { get; set; }
        public Project? Project { get; set; }

        [ForeignKey("ResourceManager")]
        public string ResourceManagerId { get; set; }
        public ResourceManager? ResourceManager { get; set; }
    }
}
