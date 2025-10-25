using Microsoft.EntityFrameworkCore;
using ResourceManagement.Data_Access_Layer.Interfaces;
using ResourceManagement.Data_Access_Layer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ResourceManagement.Data_Access_Layer.Repositories
{
    public class AlertsRepository : IAlertsRepository
    {
        private readonly ResourceManagementDbContext _context;

        public AlertsRepository(ResourceManagementDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Alert>> GetAllAlertsAsync()
        {
            return await _context.Alerts
                .AsNoTracking()
                .OrderByDescending(a => a.CreatedAt)
                .ToListAsync();
        }

        public async Task<Alert?> GetAlertByIdAsync(string id)
        {
            return await _context.Alerts
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.AlertId == id);
        }

        public async Task<bool> AddAlertAsync(Alert alert)
        {
            await _context.Alerts.AddAsync(alert);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> DeleteAlertAsync(string id)
        {
            var alert = await _context.Alerts.FindAsync(id);
            if (alert == null) return false;

            _context.Alerts.Remove(alert);
            return await _context.SaveChangesAsync() > 0;
        }
    }
}
