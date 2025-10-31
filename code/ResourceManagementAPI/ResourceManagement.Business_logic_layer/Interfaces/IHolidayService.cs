using ResourceManagement.Data_Access_Layer.DTOs;

namespace ResourceManagement.Business_logic_layer.Interfaces
{
    public interface IHolidayService
    {
        Task<IEnumerable<HolidayDto>> GetAllHolidaysAsync();
        Task<HolidayDto?> GetHolidayByHolidayIdAsync(string holidayId);
        Task<bool> AddHolidayAsync(HolidayDto holiday);
        Task<bool> UpdateHolidayByHolidayIdAsync(HolidayDto holiday);
        Task<bool> DeleteHolidayByHolidayIdAsync(string id);
    }
}
