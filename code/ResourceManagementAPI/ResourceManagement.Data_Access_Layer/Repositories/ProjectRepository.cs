using Microsoft.EntityFrameworkCore;
using ResourceManagement.Data_Access_Layer.Interfaces;
using ResourceManagement.Data_Access_Layer.Models;
using ResourceManagementAPI.Data_Access_Layer.Interfaces;

namespace ResourceManagementAPI.Repositories
{
    public class ProjectRepository : IProjectRepository
    {
        private readonly ResourceManagementDbContext _context;

        public ProjectRepository(ResourceManagementDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Project>> GetAllAsync()
        {
            return await _context.Projects
                .Include(p => p.Dept)
                .Include(p => p.Manager)
                .ToListAsync();
        }

        public async Task<Project?> GetByIdAsync(string id)
        {
            return await _context.Projects
                .Include(p => p.Dept)
                .Include(p => p.Manager)
                .FirstOrDefaultAsync(p => p.ProjId == id);
        }

        public async System.Threading.Tasks.Task AddAsync(Project project)
        {
            await _context.Projects.AddAsync(project);
        }

        public async System.Threading.Tasks.Task UpdateAsync(Project project)
        {
            _context.Projects.Update(project);
        }

        public async System.Threading.Tasks.Task DeleteAsync(string id)
        {
            var project = await _context.Projects.FindAsync(id);
            if (project != null)
                _context.Projects.Remove(project);
        }

        public async System.Threading.Tasks.Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
