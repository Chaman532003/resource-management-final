using ResourceManagement.Data_Access_Layer.DTOs;

namespace ResourceManagement.Business_logic_layer.Interfaces
{
    public interface IAlertsService
    {
        Task<IEnumerable<AlertsDto>> GetAllAlertsAsync();
        Task<AlertsDto?> GetAlertByAlertIdAsync(AlertRequest request);
        Task<bool> AddAlertAsync(AlertsDto dto);
        Task<bool> DeleteAlertByAlertIdAsync(AlertRequest request);
    }
}
