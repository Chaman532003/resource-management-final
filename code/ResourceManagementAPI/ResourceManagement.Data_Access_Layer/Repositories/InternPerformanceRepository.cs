using Microsoft.EntityFrameworkCore;
using ResourceManagement.Data_Access_Layer.Interfaces;
using ResourceManagement.Data_Access_Layer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Linq.Dynamic.Core;

namespace ResourceManagement.Data_Access_Layer.Repositories
{
    public class InternPerformanceRepository : IInternPerformanceRepository
    {
        private readonly ResourceManagementDbContext _context;
        private readonly DbSet<InternPerformance> _dbSet;

        public InternPerformanceRepository(ResourceManagementDbContext context)
        {
            _context = context;
            _dbSet = context.Set<InternPerformance>();
        }

        public async Task<IEnumerable<InternPerformance>> GetPerformancesAllAsync(string sortColumn, string sortOrder)
        {
            if (string.IsNullOrWhiteSpace(sortColumn))
                sortColumn = "TechnicalScore";
            if (string.IsNullOrWhiteSpace(sortOrder))
                sortOrder = "ASC";

            return await _dbSet
                .Include(i => i.Intern)
                .Include(e => e.EvaluatedByNavigation)
                .OrderBy($"{sortColumn} {sortOrder}")
                .ToListAsync();
        }

        public async Task<InternPerformance?> GetPerformanceByIdAsync(string id)
        {
            return await _dbSet
                .Include(i => i.Intern)
                .Include(e => e.EvaluatedByNavigation)
                .FirstOrDefaultAsync(x => x.PerfId == id);
        }

        public async Task<IEnumerable<InternPerformance>> GetPerformancesByInternIdAsync(string internId)
        {
            return await _dbSet
                .Include(i => i.Intern)
                .Include(e => e.EvaluatedByNavigation)
                .Where(x => x.InternId == internId)
                .ToListAsync();
        }

        public async Task<InternPerformance> CreatePerformanceAsync(InternPerformance entity)
        {
            _dbSet.Add(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<InternPerformance?> UpdatePerformanceAsync(InternPerformance entity)
        {
     
            var existing = await _dbSet.FirstOrDefaultAsync(p=>p.PerfId==entity.PerfId);
            if (existing == null)
                return null;

            _context.Entry(existing).CurrentValues.SetValues(entity);
            await _context.SaveChangesAsync();
            return existing;
        }

        public async Task<InternPerformance>DeletePerformanceAsync(string perfId)
        {
            var existing = await _dbSet.FindAsync(perfId);
            if (existing == null)
                return null;

            _dbSet.Remove(existing);
            await _context.SaveChangesAsync();
            return existing;
        }
    }
}
