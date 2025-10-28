using ResourceManagement.Data_Access_Layer.Models;

namespace ResourceManagement.Business_Logic_Layer.Services.Interfaces
{
    public interface IInternPerformanceService
    {

        Task<IEnumerable<InternPerformance>> GetAllPerformancesAsync(string sortColumn, string sortOrder);
        Task<InternPerformance?> GetPerformanceByIdAsync(string id);
        Task<IEnumerable<InternPerformance>> GetPerformancesByInternIdAsync(string internId);
        Task<InternPerformance> CreatePerformanceAsync(InternPerformance entity);
        Task<InternPerformance?> UpdatePerformanceAsync(InternPerformance entity);
        Task<InternPerformance> DeletePerformanceAsync(string id);

    
    }
}
