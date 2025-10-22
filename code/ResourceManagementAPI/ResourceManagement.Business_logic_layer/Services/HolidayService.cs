using ResourceManagement.Business_logic_layer.Interfaces;
using ResourceManagement.Data_Access_Layer.DTOs;
using ResourceManagement.Data_Access_Layer.Interfaces;
using ResourceManagement.Data_Access_Layer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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

        public async Task<Holiday?> GetHolidayByIdAsync(string holidayId)
        {
            return await _repository.GetHolidayByIdAsync(holidayId);
        }

        public async Task<bool> AddHolidayAsync(HolidayDto dto)
        {
            return await _repository.AddHolidayAsync(dto);
        }

        public async Task<bool> UpdateHolidayAsync(string holidayId, HolidayDto dto)
        {
            return await _repository.UpdateHolidayAsync(holidayId, dto);
        }

        public async Task<bool> DeleteHolidayAsync(string holidayId)
        {
            return await _repository.DeleteHolidayAsync(holidayId);
        }
    }
}
