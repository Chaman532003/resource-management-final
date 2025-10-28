using ResourceManagement.Business_logic_layer.Interfaces;
using ResourceManagement.Data_Access_Layer.DTOs;
using ResourceManagement.Data_Access_Layer.Interfaces;
using ResourceManagement.Data_Access_Layer.Models;

namespace ResourceManagement.Business_logic_layer.Services
{
    public class TimeSheetService : ITimeSheetService
    {
        private readonly ITimeSheetRepository _repository;

        public TimeSheetService(ITimeSheetRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<Timesheet>> GetAllTimeSheetAsync()
        {
            return await _repository.GetAllTimeSheetAsync();
        }

        public async Task<Timesheet?> GetTimesheetByTimesheetIdAsync(TimesheetRequest request)
        {
            return await _repository.GetTimesheetByTimesheetIdAsync(request);
        }

        public async Task<bool> AddTimeSheetAsync(Timesheet timesheet)
        {
            return await _repository.AddTimeSheetAsync(timesheet);
        }

        public async Task<bool> UpdateTimeSheetByTimesheetIdAsync(Timesheet timesheet)
        {
            return await _repository.UpdateTimeSheetByTimesheetIdAsync(timesheet);
        }

        public async Task<bool> DeleteTimeSheetByTimesheetIdAsync(TimesheetRequest request)
        {
            return await _repository.DeleteTimeSheetByTimesheetIdAsync(request);
        }
    }
}
