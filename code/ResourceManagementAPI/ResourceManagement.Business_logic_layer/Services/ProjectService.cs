using ResourceManagement.Business_logic_layer.Interfaces;
using ResourceManagement.Data_Access_Layer.Interfaces;
using ResourceManagement.Data_Access_Layer.Models;

namespace ResourceManagement.Business_logic_layer.Services
{
    public class ProjectService : IProjectService
    {
        private readonly IProjectRepository _repository;

        public ProjectService(IProjectRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<Project>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<Project?> GetByIdAsync(string id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async System.Threading.Tasks.Task AddAsync(Project project)
        {
            await _repository.AddAsync(project);
            await _repository.SaveAsync();
        }

        public async System.Threading.Tasks.Task UpdateAsync(Project project)
        {
            await _repository.UpdateAsync(project);
            await _repository.SaveAsync();
        }

        public async System.Threading.Tasks.Task DeleteAsync(string id)
        {
            await _repository.DeleteAsync(id);
            await _repository.SaveAsync();
        }
    }
}
