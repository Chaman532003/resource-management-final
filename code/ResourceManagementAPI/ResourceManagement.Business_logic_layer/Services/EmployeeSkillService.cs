using ResourceManagement.Business_logic_layer.Interfaces;
using ResourceManagement.Data_Access_Layer.Interfaces;
using ResourceManagement.Data_Access_Layer.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ResourceManagement.Business_logic_layer.Services
{
    public class EmployeeSkillService : IEmployeeSkillService
    {
        private readonly IEmployeeSkillRepository _employeeSkillRepository;

        public EmployeeSkillService(IEmployeeSkillRepository employeeSkillRepository)
        {
            _employeeSkillRepository = employeeSkillRepository;
        }

        public async Task<EmployeeSkill> AddEmployeeSkill(EmployeeSkill employeeSkill)
        {
            return await _employeeSkillRepository.AddEmployeeSkill(employeeSkill);
        }

        public async Task<bool> DeleteEmployeeSkill(string empSkillId)
        {
            return await _employeeSkillRepository.DeleteEmployeeSkill(empSkillId);
        }

        public async Task<IEnumerable<EmployeeSkill>> GetAllEmployeeSkills()
        {
            return await _employeeSkillRepository.GetAllEmployeeSkills();
        }

        public async Task<EmployeeSkill> GetEmployeeSkillById(string empSkillId)
        {
            return await _employeeSkillRepository.GetEmployeeSkillById(empSkillId);
        }

        public async Task<EmployeeSkill> UpdateEmployeeSkill(EmployeeSkill employeeSkill)
        {
            return await _employeeSkillRepository.UpdateEmployeeSkill(employeeSkill);
        }
    }
}
