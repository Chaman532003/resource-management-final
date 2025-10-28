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
    public class TimeSheetService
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

        public async Task<Timesheet?> GetTimesheetByTimesheetIdAsync(Timesheet timesheet)
        {
            return await _repository.GetTimesheetByTimesheetIdAsync(timesheet);
        }

        public async Task<bool> AddAsync(Timesheet timesheet)
        {
            return await _repository.AddAsync(timesheet);
        }

        public async Task<bool> UpdateTimeSheetByTimesheetIdAsync(Timesheet timesheet)
        {
            return await _repository.UpdateTimeSheetByTimesheetIdAsync(timesheet);
        }

        public async Task<bool> DeleteTimeSheetByTimesheetIdAsync(Timesheet timesheet)
        {
            return await _repository.DeleteTimeSheetByTimesheetIdAsync(timesheet);
        }

    }
}
