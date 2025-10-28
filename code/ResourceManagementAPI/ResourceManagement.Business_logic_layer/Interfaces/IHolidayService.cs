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
<<<<<<< HEAD
        Task<Holiday?> GetHolidayByHolidayIdAsync(HolidayRequest request);
=======
        Task<Holiday?> GetHolidayAsync(string id);
>>>>>>> 9d0d84f521c8c857604951b0dfc9a9b596534474
        Task<bool> AddHolidayAsync(Holiday holiday);
        Task<bool> UpdateHolidayByHolidayIdAsync(Holiday holiday);
        Task<bool> DeleteHolidayByHolidayIdAsync(HolidayRequest request);

    }
}
