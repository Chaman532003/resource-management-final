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
    public class AlertsService : IAlertsService
    {
        private readonly IAlertsRepository _repository;

        public AlertsService(IAlertsRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<Alert>> GetAllAlertsAsync()
        {
            return await _repository.GetAllAlertsAsync();
        }

        public async Task<Alert?> GetAlertByAlertIdAsync(AlertRequest request)
        {
            return await _repository.GetAlertByAlertIdAsync(request);
        }

        public async Task<bool> AddAlertAsync(Alert alert)
        {
            alert.CreatedAt = DateTime.UtcNow;
            return await _repository.AddAlertAsync(alert);
        }

        public async Task<bool> DeleteAlertByAlertIdAsync(AlertRequest request)
        {
            return await _repository.DeleteAlertByAlertIdAsync(request);
        }
    }
}
