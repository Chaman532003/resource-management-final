using ResourceManagement.Data_Access_Layer.DTOs;

using System.Collections.Generic;
using System.Threading.Tasks;


namespace ResourceManagement.Business_logic_layer.Interfaces
{
    public interface ITimeSheetService
    {
        Task<IEnumerable<TimeSheetDto>> GetAllTimeSheetAsync();

        Task<TimeSheetDto?> GetTimesheetByTimesheetIdAsync(TimesheetRequest request);
        Task<bool> AddTimeSheetAsync(TimeSheetDto dto);
        Task<bool> UpdateTimeSheetByTimesheetIdAsync(TimeSheetDto dto);
        Task<bool> DeleteTimeSheetByTimesheetIdAsync(TimesheetRequest request);

    }
}
