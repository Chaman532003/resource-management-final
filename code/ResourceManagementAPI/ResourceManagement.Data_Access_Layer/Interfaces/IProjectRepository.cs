using ResourceManagement.Data_Access_Layer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ResourceManagement.Data_Access_Layer.Interfaces
{

        public interface IProjectRepository
        {

        Task<IEnumerable<Project>> GetAllAsync();
        Task<Project?> GetAsync(Project project);
        System.Threading.Tasks.Task AddAsync(Project project);
        System.Threading.Tasks.Task UpdateAsync(Project project);
        System.Threading.Tasks.Task DeleteAsync(string id);
        System.Threading.Tasks.Task SaveAsync();
    }
    }



