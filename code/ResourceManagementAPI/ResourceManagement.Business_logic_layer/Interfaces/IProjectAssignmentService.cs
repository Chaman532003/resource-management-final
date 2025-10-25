using ResourceManagement.Data_Access_Layer.DTOs;
using ResourceManagement.Data_Access_Layer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ResourceManagement.Business_logic_layer.Interfaces
{
    public interface IProjectAssignmentService
    {
        Task<IEnumerable<ProjectAssignment>> GetAllAssignmentsAsync();
        Task<ProjectAssignment?> GetAssignmentByIdAsync(ProjectAssignmentRequest request);
        Task<bool> AddAssignmentAsync(ProjectAssignment assignment);
        Task<bool> UpdateAssignmentAsync(ProjectAssignment assignment);
        Task<bool> DeleteAssignmentAsync(ProjectAssignmentRequest request);
    }
}
