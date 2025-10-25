using Microsoft.EntityFrameworkCore;
using ResourceManagement.Data_Access_Layer.Interfaces;
using ResourceManagement.Data_Access_Layer.Models;

namespace ResourceManagement.Data_Access_Layer.Repositories
{
    public class HolidayRepository : IHolidayRepository
    {
        private readonly ResourceManagementDbContext _context;

        public HolidayRepository(ResourceManagementDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Holiday>> GetAllHolidaysAsync()
        {
            return await _context.Holidays
                .AsNoTracking()
                .OrderBy(h => h.HolidayDate)
                .ToListAsync();
        }

        public async Task<Holiday?> GetHolidayAsync(Holiday holiday)
        {
            return await _context.Holidays
                .AsNoTracking()
                .FirstOrDefaultAsync(h => h.HolidayId == holiday.HolidayId);
        }

        public async Task<bool> AddHolidayAsync(Holiday holiday)
        {
            await _context.Holidays.AddAsync(holiday);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> UpdateHolidayAsync(Holiday holiday)
        {
            _context.Holidays.Update(holiday);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> DeleteHolidayAsync(string id)
        {
            var holiday = await _context.Holidays.FindAsync(id);
            if (holiday == null) return false;

            _context.Holidays.Remove(holiday);
            return await _context.SaveChangesAsync() > 0;
        }
    }
}
