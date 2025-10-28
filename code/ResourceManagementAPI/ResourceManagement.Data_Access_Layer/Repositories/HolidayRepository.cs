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

<<<<<<< HEAD
        public async Task<Holiday?> GetHolidayByHolidayIdAsync(HolidayRequest request)
=======
        public async Task<Holiday?> GetHolidayAsync(string id )
>>>>>>> 9d0d84f521c8c857604951b0dfc9a9b596534474
        {
            if (request == null || string.IsNullOrEmpty(request.HolidayId))
                return null;

            return await _context.Holidays
                .AsNoTracking()
<<<<<<< HEAD
                .FirstOrDefaultAsync(h => h.HolidayId == request.HolidayId);
        }

        
=======
                .FirstOrDefaultAsync(h => h.HolidayId == id);

        }


>>>>>>> 9d0d84f521c8c857604951b0dfc9a9b596534474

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

        
        public async Task<bool> DeleteHolidayByHolidayIdAsync(HolidayRequest request)
        {
            

            var holiday = await _context.Holidays
                .FirstOrDefaultAsync(h => h.HolidayId == request.HolidayId);

            if (holiday == null) return false;

            _context.Holidays.Remove(holiday);
            return await _context.SaveChangesAsync() > 0;
        }

    }
}
