using AutoMapper;
using Microsoft.EntityFrameworkCore;
using ResourceManagement.Data_Access_Layer.DTOs;
using ResourceManagement.Data_Access_Layer.Interfaces;
using ResourceManagement.Data_Access_Layer.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
using Task = System.Threading.Tasks.Task;

namespace ResourceManagement.Data_Access_Layer.Repositories
{
    public class ProjectRepository : IProjectRepository
    {
        private readonly ResourceManagementDbContext _context;
        private readonly IMapper _mapper;

        public ProjectRepository(ResourceManagementDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<IEnumerable<Project>> GetAllProjectsAsync()
        {
            return await _context.Projects.ToListAsync();
        }

        public async Task<Project?> GetProjectByIdAsync(ProjectIdDto idDto)
        {
            return await _context.Projects.FirstOrDefaultAsync(p => p.ProjId == idDto.ProjId);
        }

        public async Task AddProjectAsync(ProjectDto projectDto)
        {
            var project = _mapper.Map<Project>(projectDto);
            await _context.Projects.AddAsync(project);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateProjectAsync(ProjectDto projectDto)
        {
            var existingProject = await _context.Projects.FirstOrDefaultAsync(p => p.ProjId == projectDto.ProjId);
            if (existingProject != null)
            {
                _mapper.Map(projectDto, existingProject);
                await _context.SaveChangesAsync();
            }
        }

        public async Task DeleteProjectAsync(ProjectIdDto idDto)
        {
            var project = await _context.Projects.FirstOrDefaultAsync(p => p.ProjId == idDto.ProjId);
            if (project != null)
            {
                _context.Projects.Remove(project);
                await _context.SaveChangesAsync();
            }
        }
    }
}
