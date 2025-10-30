using ResourceManagement.Data_Access_Layer.Models;

namespace ResourceManagement.Data_Access_Layer.Interfaces
{
    public interface ITimeSheetRepository
    {
        Task<IEnumerable<Timesheet>> GetAllTimeSheetAsync();
        Task<Timesheet?> GetTimesheetByTimesheetIdAsync(string timesheetId);
        Task<bool> AddTimeSheetAsync(Timesheet timesheet);
        Task<bool> UpdateTimeSheetByTimesheetIdAsync(Timesheet timesheet);
        Task<bool> DeleteTimeSheetByTimesheetIdAsync(string timesheetId);
    }
}
