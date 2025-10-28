using ResourceManagement.Data_Access_Layer.Models;

namespace ResourceManagement.Data_Access_Layer.Interfaces
{
    public interface IInternPerformanceRepository
    {

        Task<IEnumerable<InternPerformance>> GetPerformancesAllAsync(string sortColumn, string sortOrder);
        Task<InternPerformance?> GetPerformanceByIdAsync(string perfId);
        Task<IEnumerable<InternPerformance>> GetPerformancesByInternIdAsync(string internId);
        Task<InternPerformance> CreatePerformanceAsync(InternPerformance performance);
        Task<InternPerformance> UpdatePerformanceAsync(InternPerformance performance);
        Task<InternPerformance> DeletePerformanceAsync(string perfId);


    }
}
