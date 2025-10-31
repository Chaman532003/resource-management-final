using ResourceManagement.Data_Access_Layer.DTOs;

namespace ResourceManagement.Business_logic_layer.Interfaces
{
    public interface IEmployeeSkillService
    {
        Task<IEnumerable<EmployeeSkillDto>> GetAllEmployeeSkills();
        Task<EmployeeSkillDto> GetEmployeeSkillById(string empSkillId);
        Task<EmployeeSkillDto> AddEmployeeSkill(EmployeeSkillDto employeeSkill);
        Task<EmployeeSkillDto> UpdateEmployeeSkill(EmployeeSkillDto employeeSkill);
        Task<bool> DeleteEmployeeSkill(string empSkillId);
    }
}
