using ResourceManagement.Data_Access_Layer.DTOs;
using ResourceManagement.Data_Access_Layer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ResourceManagement.Data_Access_Layer.Interfaces
{
    public interface IAlertsRepository
    {
        Task<IEnumerable<Alert>> GetAllAlertsAsync();
        Task<Alert?> GetAlertByAlertIdAsync(AlertRequest request);
        Task<bool> AddAlertAsync(Alert alert);
        Task<bool> DeleteAlertByAlertIdAsync(AlertRequest request);
    }
}
