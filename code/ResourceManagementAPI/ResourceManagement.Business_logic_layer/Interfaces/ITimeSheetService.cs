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
        Task<Timesheet?> GetTimesheetByTimesheetIdAsync(Timesheet timesheet);
        Task<bool> AddAsync(Timesheet timesheet);
        Task<bool> UpdateTimeSheetByTimesheetIdAsync(Timesheet timesheet);
        Task<bool> DeleteTimeSheetByTimesheetIdAsync(Timesheet timesheet);
    }
}
