using ResourceManagement.Data_Access_Layer.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ResourceManagement.Data_Access_Layer.Interfaces
{
    public interface IEmployeeSkillRepository
    {
        Task<IEnumerable<EmployeeSkill>> GetAllEmployeeSkills();
        Task<EmployeeSkill> GetEmployeeSkillById(string empSkillId);
        Task<EmployeeSkill> AddEmployeeSkill(EmployeeSkill employeeSkill);
        Task<EmployeeSkill> UpdateEmployeeSkill(EmployeeSkill employeeSkill);
        Task<bool> DeleteEmployeeSkill(string empSkillId);
    }
}
