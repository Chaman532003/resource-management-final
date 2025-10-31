using AutoMapper;
using ResourceManagement.Business_logic_layer.Interfaces;
using ResourceManagement.Data_Access_Layer.DTOs;
using ResourceManagement.Data_Access_Layer.Interfaces;
using ResourceManagement.Data_Access_Layer.Models;

namespace ResourceManagement.Business_logic_layer.Services
{
    public class TimeSheetService : ITimeSheetService
    {
        private readonly ITimeSheetRepository _repository;
        private readonly IMapper _mapper;

        public TimeSheetService(ITimeSheetRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public TimeSheetService(ITimeSheetRepository repository)
        {
            _repository = repository;
           
        }

        public async Task<IEnumerable<TimeSheetDto>> GetAllTimeSheetAsync()
        {
            var timesheets = await _repository.GetAllTimeSheetAsync();
            return _mapper.Map<IEnumerable<TimeSheetDto>>(timesheets);
        }

        public async Task<TimeSheetDto?> GetTimesheetByTimesheetIdAsync(TimesheetRequest req)
        {
            var timesheet = await _repository.GetTimesheetByTimesheetIdAsync(req.TimesheetId);
            return _mapper.Map<TimeSheetDto?>(timesheet);
        }

        public async Task<bool> AddTimeSheetAsync(TimeSheetDto timesheetDto)
        {
            var timesheet = _mapper.Map<Timesheet>(timesheetDto);
            return await _repository.AddTimeSheetAsync(timesheet);
        }

        public async Task<bool> UpdateTimeSheetByTimesheetIdAsync(TimeSheetDto timesheetDto)
        {
            var timesheet = _mapper.Map<Timesheet>(timesheetDto);
            return await _repository.UpdateTimeSheetByTimesheetIdAsync(timesheet);
        }

        public async Task<bool> DeleteTimeSheetByTimesheetIdAsync(TimesheetRequest request)
        {
            return await _repository.DeleteTimeSheetByTimesheetIdAsync(request.TimesheetId);
        }
    }
}
