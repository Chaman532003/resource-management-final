using ResourceManagement.Data_Access_Layer.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ResourceManagement.Business_logic_layer.Interfaces
{
    public interface IEmployeeSkillService
    {
        Task<IEnumerable<EmployeeSkill>> GetAllEmployeeSkills();
        Task<EmployeeSkill> GetEmployeeSkillById(string empSkillId);
        Task<EmployeeSkill> AddEmployeeSkill(EmployeeSkill employeeSkill);
        Task<EmployeeSkill> UpdateEmployeeSkill(EmployeeSkill employeeSkill);
        Task<bool> DeleteEmployeeSkill(string empSkillId);
    }
}
