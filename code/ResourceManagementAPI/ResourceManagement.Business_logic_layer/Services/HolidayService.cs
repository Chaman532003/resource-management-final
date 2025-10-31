using AutoMapper;
using ResourceManagement.Business_logic_layer.Interfaces;
using ResourceManagement.Data_Access_Layer.DTOs;
using ResourceManagement.Data_Access_Layer.Interfaces;
using ResourceManagement.Data_Access_Layer.Models;

namespace ResourceManagement.Business_logic_layer.Services
{
    public class HolidayService : IHolidayService
    {
        private readonly IHolidayRepository _repository;
        private readonly IMapper _mapper;

        public HolidayService(IHolidayRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }
        public HolidayService(IHolidayRepository repository)
        {
            _repository = repository;
            
        }

        public async Task<IEnumerable<HolidayDto>> GetAllHolidaysAsync()
        {
            var holidays = await _repository.GetAllHolidaysAsync();
            return _mapper.Map<IEnumerable<HolidayDto>>(holidays);
        }

        public async Task<HolidayDto?> GetHolidayByHolidayIdAsync(string holidayId)
        {
            var result = await _repository.GetHolidayByHolidayIdAsync(holidayId);
            return _mapper.Map<HolidayDto?>(result);
        }

        public async Task<bool> AddHolidayAsync(HolidayDto holiday)
        {
            var holidayModel = _mapper.Map<Holiday>(holiday);
            holidayModel.CreatedAt = DateTime.UtcNow;
            return await _repository.AddHolidayAsync(holidayModel);
        }

        public async Task<bool> UpdateHolidayByHolidayIdAsync(HolidayDto holiday)
        {
            var holidayModel = _mapper.Map<Holiday>(holiday);
            return await _repository.UpdateHolidayByHolidayIdAsync(holidayModel);
        }

        public async Task<bool> DeleteHolidayByHolidayIdAsync(string id)
        {
            return await _repository.DeleteHolidayByHolidayIdAsync(id);
        }
    }
}
