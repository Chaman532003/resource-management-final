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

        public async Task<Holiday?> GetHolidayByIdAsync(string holidayId)
        {
            return await _context.Holidays
                .AsNoTracking()
                .FirstOrDefaultAsync(h => h.HolidayId == holidayId);
        }

        public async Task<bool> AddHolidayAsync(HolidayDto dto)
        {
            if (dto == null) return false;

            var holiday = new Holiday
            {
                HolidayId = Guid.NewGuid().ToString(),
                HolidayName = dto.HolidayName,
                HolidayDate = dto.HolidayDate,
                Country = dto.Country,
                CreatedAt = DateTime.UtcNow
            };

            await _context.Holidays.AddAsync(holiday);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> UpdateHolidayAsync(string holidayId, HolidayDto dto)
        {
            if (string.IsNullOrWhiteSpace(holidayId) || dto == null) return false;

            var holiday = await _context.Holidays.FindAsync(holidayId);
            if (holiday == null) return false;

            holiday.HolidayName = dto.HolidayName;
            holiday.HolidayDate = dto.HolidayDate;
            holiday.Country = dto.Country;

            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> DeleteHolidayAsync(string holidayId)
        {
            var holiday = await _context.Holidays.FindAsync(holidayId);
            if (holiday == null) return false;

            _context.Holidays.Remove(holiday);
            return await _context.SaveChangesAsync() > 0;
        }
    }
}
