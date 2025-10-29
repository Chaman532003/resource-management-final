using ResourceManagement.Data_Access_Layer.DTOs;
using ResourceManagement.Data_Access_Layer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ResourceManagement.Business_logic_layer.Interfaces
{
    public interface ITimeSheetService
    {
        Task<IEnumerable<Timesheet>> GetAllTimeSheetAsync();
        Task<Timesheet?> GetTimesheetByTimesheetIdAsync(TimesheetRequest request);
        Task<bool> AddTimeSheetAsync(Timesheet timesheet);
        Task<bool> UpdateTimeSheetByTimesheetIdAsync(Timesheet timesheet);
        Task<bool> DeleteTimeSheetByTimesheetIdAsync(TimesheetRequest request);
    }
}
