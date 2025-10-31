using Microsoft.EntityFrameworkCore;
using ResourceManagement.Data_Access_Layer.DTOs;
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

        public async Task<Holiday?> GetHolidayByHolidayIdAsync(string id )

        {
            if (id == null || string.IsNullOrEmpty(id))
                return null;

            return await _context.Holidays
                .AsNoTracking()
                .FirstOrDefaultAsync(h => h.HolidayId == id);
        }


        public async Task<bool> AddHolidayAsync(Holiday holiday)
        {
            await _context.Holidays.AddAsync(holiday);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> UpdateHolidayByHolidayIdAsync(Holiday holiday)
        {
            _context.Holidays.Update(holiday);
            return await _context.SaveChangesAsync() > 0;
        }

        
        public async Task<bool> DeleteHolidayByHolidayIdAsync(string id)
        {
            

            var holiday = await _context.Holidays
                .FirstOrDefaultAsync(h => h.HolidayId == id);

            if (holiday == null) return false;

            _context.Holidays.Remove(holiday);
            return await _context.SaveChangesAsync() > 0;
        }

    }
}
