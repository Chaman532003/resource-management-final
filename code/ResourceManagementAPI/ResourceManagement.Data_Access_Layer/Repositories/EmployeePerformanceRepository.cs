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
    public class EmployeePerformanceRepository : IEmployeePerformanceRepository
    {
        private readonly ResourceManagementDbContext _context;

        public EmployeePerformanceRepository(ResourceManagementDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<EmployeePerformance>> GetAllEmployeePerformancesAsync()
        {
            return await _context.EmployeePerformances
                .AsNoTracking()
                .Include(ep => ep.Employee)
                .Include(ep => ep.EvaluatedByNavigation)
                .OrderByDescending(ep => ep.CreatedAt)
                .ToListAsync();
        }

        public async Task<EmployeePerformance?> GetEmployeePerformanceByPerformanceIdAsync(EmployeePerformanceRequest request)
        {
            return await _context.EmployeePerformances
                .AsNoTracking()
                .Include(ep => ep.Employee)
                .Include(ep => ep.EvaluatedByNavigation)
                .FirstOrDefaultAsync(ep => ep.EmpPerfId == request.EmpPerfId);
        }

        public async Task<bool> AddEmployeePerformanceAsync(EmployeePerformance performance)
        {
            await _context.EmployeePerformances.AddAsync(performance);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> UpdateEmployeePerformanceByPerformanceIdAsync(EmployeePerformance performance)
        {
            _context.EmployeePerformances.Update(performance);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> DeleteEmployeePerformanceByPerformanceIdAsync(EmployeePerformanceRequest request)
        {
            var existing = await _context.EmployeePerformances.FindAsync(request.EmpPerfId);
            if (existing == null) return false;

            _context.EmployeePerformances.Remove(existing);
            return await _context.SaveChangesAsync() > 0;
        }
    }
}
