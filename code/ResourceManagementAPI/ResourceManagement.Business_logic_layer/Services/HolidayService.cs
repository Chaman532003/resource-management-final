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

        public async Task<Holiday?> GetHolidayByIdAsync(HolidayRequest request)
        {
            return await _repository.GetHolidayByIdAsync(request);
        }

        public async Task<bool> AddHolidayAsync(Holiday holiday)
        {
            holiday.CreatedAt = DateTime.UtcNow;
            return await _repository.AddHolidayAsync(holiday);
        }

        public async Task<bool> UpdateHolidayAsync(Holiday holiday)
        {
            return await _repository.UpdateHolidayAsync(holiday);
        }

        public async Task<bool> DeleteHolidayAsync(HolidayRequest request)
        {
            return await _repository.DeleteHolidayAsync(request);
        }
        
    }
}
