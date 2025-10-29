using ResourceManagement.Business_logic_layer.Interfaces;
using ResourceManagement.Data_Access_Layer.DTOs;
using ResourceManagement.Data_Access_Layer.Interfaces;
using ResourceManagement.Data_Access_Layer.Models;

namespace ResourceManagement.Business_logic_layer.Services
{
    public class HolidayService : IHolidayService
    {
        private readonly IHolidayRepository _repository;

        public HolidayService(IHolidayRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<Holiday>> GetAllHolidaysAsync()
        {
            return await _repository.GetAllHolidaysAsync();
        }

        public async Task<Holiday?> GetHolidayByHolidayIdAsync(HolidayRequest request)
        {
            return await _repository.GetHolidayByHolidayIdAsync(request);
        }


        public async Task<bool> AddHolidayAsync(Holiday holiday)
        {
            holiday.CreatedAt = DateTime.UtcNow;
            return await _repository.AddHolidayAsync(holiday);
        }

        public async Task<bool> UpdateHolidayByHolidayIdAsync(Holiday holiday)
        {
            return await _repository.UpdateHolidayByHolidayIdAsync(holiday);
        }

        public async Task<bool> DeleteHolidayByHolidayIdAsync(HolidayRequest request)
        {
            return await _repository.DeleteHolidayByHolidayIdAsync(request);
        }
        
    }
}
