using Microsoft.EntityFrameworkCore;
using ResourceManagement.Data_Access_Layer.DTOs;
using ResourceManagement.Data_Access_Layer.Interfaces;
using ResourceManagement.Data_Access_Layer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ResourceManagement.Data_Access_Layer.Repositories
{
    public class ProjectAssignmentRepository : IProjectAssignmentRepository
    {
        private readonly ResourceManagementDbContext _context;

        public ProjectAssignmentRepository(ResourceManagementDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ProjectAssignment>> GetAllAssignmentsAsync()
        {
            return await _context.ProjectAssignments
                .AsNoTracking()
                .Include(pa => pa.Employee)
                .Include(pa => pa.Project)
                .OrderBy(pa => pa.AllocationDate)
                .ToListAsync();
        }

        public async Task<ProjectAssignment?> GetAssignmentByAssignmentIdAsync(ProjectAssignmentRequest request)
        {
            return await _context.ProjectAssignments
                .AsNoTracking()
                .Include(pa => pa.Employee)
                .Include(pa => pa.Project)
                .FirstOrDefaultAsync(pa => pa.AssignmentId == request.AssignmentId);
        }

        public async Task<bool> AddProjectAssignmentAsync(ProjectAssignment assignment)
        {
            await _context.ProjectAssignments.AddAsync(assignment);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> UpdateAssignmentByAssignmentIdAsync(ProjectAssignment assignment)
        {
            _context.ProjectAssignments.Update(assignment);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> DeleteAssignmentByAssignmentIdAsync(ProjectAssignmentRequest request)
        {
            var assignment = await _context.ProjectAssignments.FindAsync(request.AssignmentId);
            if (assignment == null) return false;

            _context.ProjectAssignments.Remove(assignment);
            return await _context.SaveChangesAsync() > 0;
        }
    }
}
