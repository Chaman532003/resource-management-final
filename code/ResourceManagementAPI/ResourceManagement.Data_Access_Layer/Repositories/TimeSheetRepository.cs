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
    public class TimeSheetRepository : ITimeSheetRepository
    {
        private readonly ResourceManagementDbContext _context;

        public TimeSheetRepository(ResourceManagementDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Timesheet>> GetAllTimeSheetAsync()
        {
            return await _context.Timesheets
                .AsNoTracking()
                .OrderBy(ts => ts.WorkDate)
                .ToListAsync();
        }

        public async Task<Timesheet?> GetTimesheetByTimesheetIdAsync(Timesheet timesheet)
        {
            return await _context.Timesheets
                .AsNoTracking()
                .FirstOrDefaultAsync(ts => ts.TimesheetId == timesheet.TimesheetId);
        }

        public async Task<bool> AddAsync(Timesheet timesheet)
        {
            await _context.Timesheets.AddAsync(timesheet);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> UpdateTimeSheetByTimesheetIdAsync(Timesheet timesheet)
        {
            _context.Timesheets.Update(timesheet);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> DeleteTimeSheetByTimesheetIdAsync(Timesheet timesheet)
        {
            var existing = await _context.Timesheets.FindAsync(timesheet.TimesheetId);
            if (existing == null) return false;

            _context.Timesheets.Remove(existing);
            return await _context.SaveChangesAsync() > 0;
        }
    }
}
