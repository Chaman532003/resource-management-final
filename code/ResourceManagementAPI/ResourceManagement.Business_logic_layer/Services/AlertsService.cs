using AutoMapper;
using ResourceManagement.Business_logic_layer.Interfaces;
using ResourceManagement.Data_Access_Layer.DTOs;
using ResourceManagement.Data_Access_Layer.Interfaces;
using ResourceManagement.Data_Access_Layer.Models;

namespace ResourceManagement.Business_logic_layer.Services
{
    public class AlertsService : IAlertsService
    {
        private readonly IAlertsRepository _repository;
        private readonly IMapper _mapper;

        public AlertsService(IAlertsRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public AlertsService(IAlertsRepository repository)
        {
            _repository = repository;
           
        }

        public async Task<IEnumerable<AlertsDto>> GetAllAlertsAsync()
        {
            var alerts = await _repository.GetAllAlertsAsync();
            return _mapper.Map<IEnumerable<AlertsDto>>(alerts);
        }

        public async Task<AlertsDto?> GetAlertByAlertIdAsync(AlertRequest request)
        {
            var alert = await _repository.GetAlertByAlertIdAsync(request.AlertId);
            return _mapper.Map<AlertsDto?>(alert);
        }

        public async Task<bool> AddAlertAsync(AlertsDto dto)
        {
            var alert = _mapper.Map<Alert>(dto);
            alert.CreatedAt = DateTime.UtcNow;
            return await _repository.AddAlertAsync(alert);
        }

        public async Task<bool> DeleteAlertByAlertIdAsync(AlertRequest request)
        {
            return await _repository.DeleteAlertByAlertIdAsync(request.AlertId);
        }
    }
}


