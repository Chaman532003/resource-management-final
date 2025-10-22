using ResourceManagement.Data_Access_Layer.DTOs;
using ResourceManagement.Data_Access_Layer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ResourceManagement.Business_logic_layer.Interfaces
{
    public interface IHolidayService
    {
        Task<IEnumerable<Holiday>> GetAllHolidaysAsync();
        Task<Holiday?> GetHolidayByIdAsync(string holidayId);
        Task<bool> AddHolidayAsync(HolidayDto dto);
        Task<bool> UpdateHolidayAsync(string holidayId, HolidayDto dto);
        Task<bool> DeleteHolidayAsync(string holidayId);

    }
}
