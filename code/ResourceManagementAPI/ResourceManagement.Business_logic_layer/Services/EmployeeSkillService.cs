using AutoMapper;
using ResourceManagement.Business_logic_layer.Interfaces;
using ResourceManagement.Data_Access_Layer.DTOs;
using ResourceManagement.Data_Access_Layer.Interfaces;
using ResourceManagement.Data_Access_Layer.Models;

namespace ResourceManagement.Business_logic_layer.Services
{
    public class EmployeeSkillService : IEmployeeSkillService
    {
        private readonly IEmployeeSkillRepository _employeeSkillRepository;
        private readonly IMapper _mapper;

        public EmployeeSkillService(IEmployeeSkillRepository employeeSkillRepository, IMapper mapper)
        {
            _employeeSkillRepository = employeeSkillRepository;
            _mapper = mapper;
        }
        public EmployeeSkillService(IEmployeeSkillRepository employeeSkillRepository)
        {
            _employeeSkillRepository = employeeSkillRepository;
          
        }

        public async Task<IEnumerable<EmployeeSkillDto>> GetAllEmployeeSkills()
        {
            var skills = await _employeeSkillRepository.GetAllEmployeeSkills();
            return _mapper.Map<IEnumerable<EmployeeSkillDto>>(skills);
        }

        public async Task<EmployeeSkillDto> GetEmployeeSkillById(string empSkillId)
        {
            var skill = await _employeeSkillRepository.GetEmployeeSkillById(empSkillId);
            return _mapper.Map<EmployeeSkillDto>(skill);
        }

        public async Task<EmployeeSkillDto> AddEmployeeSkill(EmployeeSkillDto employeeSkillDto)
        {
            var employeeSkill = _mapper.Map<EmployeeSkill>(employeeSkillDto);
            var added = await _employeeSkillRepository.AddEmployeeSkill(employeeSkill);
            return _mapper.Map<EmployeeSkillDto>(added);
        }

        public async Task<EmployeeSkillDto> UpdateEmployeeSkill(EmployeeSkillDto employeeSkillDto)
        {
            var employeeSkill = _mapper.Map<EmployeeSkill>(employeeSkillDto);
            var updated = await _employeeSkillRepository.UpdateEmployeeSkill(employeeSkill);
            return _mapper.Map<EmployeeSkillDto>(updated);
        }

        public async Task<bool> DeleteEmployeeSkill(string empSkillId)
        {
            return await _employeeSkillRepository.DeleteEmployeeSkill(empSkillId);
        }
    }
}
