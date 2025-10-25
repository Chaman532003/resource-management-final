using ResourceManagement.Data_Access_Layer.Models;

namespace ResourceManagement.Data_Access_Layer.Interfaces
{
    public interface IInternPerformanceRepository
    {
        Task<IEnumerable<InternPerformance>> GetAllAsync(string sortColumn, string sortOrder);
        Task<InternPerformance?> GetByIdAsync(string perfId);
        Task<IEnumerable<InternPerformance>> GetByInternIdAsync(string internId);
        Task<InternPerformance> AddAsync(InternPerformance performance);
        Task<InternPerformance> UpdateAsync(string perfId,InternPerformance performance);
        Task<InternPerformance> DeleteAsync(string perfId);

    }
}
