using ResourceManagement.Data_Access_Layer.DTOs;

namespace ResourceManagement.Business_Logic_Layer.Services.Interfaces
{
    public interface IInternPerformanceService
    {
        Task<IEnumerable<InternPerformanceDTO>> GetAllPerformancesAsync(string sortColumn, string sortOrder);
        Task<InternPerformanceDTO?> GetPerformanceByIdAsync(string id);
        Task<IEnumerable<InternPerformanceDTO>> GetPerformancesByInternIdAsync(string internId);
        Task<InternPerformanceDTO> CreatePerformanceAsync(InternPerformanceDTO dto);
        Task<InternPerformanceDTO?> UpdatePerformanceAsync(InternPerformanceDTO dto);
        Task<InternPerformanceDTO?> DeletePerformanceAsync(string id);
    }
}
