using ResourceManagement.Data_Access_Layer.DTOs;
using ResourceManagement.Data_Access_Layer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ResourceManagement.Data_Access_Layer.Interfaces
{
    public interface IHolidayRepository
    {
        Task<IEnumerable<Holiday>> GetAllHolidaysAsync();
        Task<Holiday?> GetHolidayByHolidayIdAsync(HolidayRequest request);
        Task<bool> AddHolidayAsync(Holiday holiday);
        Task<bool> UpdateHolidayByHolidayIdAsync(Holiday holiday);
        Task<bool> DeleteHolidayByHolidayIdAsync(HolidayRequest request);
    }
}
