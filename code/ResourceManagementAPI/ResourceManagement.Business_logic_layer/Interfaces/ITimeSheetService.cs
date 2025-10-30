using ResourceManagement.Data_Access_Layer.DTOs;

namespace ResourceManagement.Business_logic_layer.Interfaces
{
    public interface ITimeSheetService
    {
        Task<IEnumerable<TimeSheetDto>> GetAllTimeSheetAsync();
        Task<TimeSheetDto?> GetTimesheetByTimesheetIdAsync(string timesheetId);
        Task<bool> AddTimeSheetAsync(TimeSheetDto timesheet);
        Task<bool> UpdateTimeSheetByTimesheetIdAsync(TimeSheetDto timesheet);
        Task<bool> DeleteTimeSheetByTimesheetIdAsync(string timesheetId);
    }
}
