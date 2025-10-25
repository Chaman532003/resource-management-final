using ResourceManagement.Data_Access_Layer.Models;

namespace ResourceManagement.Business_Logic_Layer.Services.Interfaces
{
    public interface IInternPerformanceService
    {
        Task<IEnumerable<InternPerformance>> GetAllAsync(string sortColumn, string sortOrder);
        Task<InternPerformance?> GetByIdAsync(string id);
        Task<IEnumerable<InternPerformance>> GetByInternIdAsync(string internId);
        Task<InternPerformance> AddAsync(InternPerformance entity);
        Task<InternPerformance?> UpdateAsync(string id, InternPerformance entity);
        Task<InternPerformance> DeleteAsync(string id);
    }
}
