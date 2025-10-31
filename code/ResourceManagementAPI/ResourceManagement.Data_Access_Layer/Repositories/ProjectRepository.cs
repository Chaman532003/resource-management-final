using Microsoft.EntityFrameworkCore;
using ResourceManagement.Data_Access_Layer.Interfaces;
using ResourceManagement.Data_Access_Layer.Models;

namespace ResourceManagement.Data_Access_Layer.Repositories
{
    public class ProjectRepository : IProjectRepository
    {
        private readonly ResourceManagementDbContext _context;

        public ProjectRepository(ResourceManagementDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Project>> GetAllProjectsAsync()
        {
            return await _context.Projects.ToListAsync();
        }

        public async Task<Project?> GetProjectByIdAsync(string projectId)
        {
            return await _context.Projects.FirstOrDefaultAsync(p => p.ProjId == projectId);
        }

        public async Task<Project> AddProjectAsync(Project project)
        {
            await _context.Projects.AddAsync(project);
            await _context.SaveChangesAsync();
            return project;
        }

        public async Task<Project> UpdateProjectAsync(Project project)
        {
            var existingProject = await _context.Projects.FirstOrDefaultAsync(p => p.ProjId == project.ProjId);
            if (existingProject != null)
            {
                _context.Projects.Update(project);
                await _context.SaveChangesAsync();
                return project;
            }
            return null;
        }

        public async Task<bool> DeleteProjectAsync(string projectId)
        {
            var project = await _context.Projects.FirstOrDefaultAsync(p => p.ProjId == projectId);
            if (project != null)
            {
                _context.Projects.Remove(project);
                await _context.SaveChangesAsync();
                return true;
            }
            return false;
        }
    }
}
