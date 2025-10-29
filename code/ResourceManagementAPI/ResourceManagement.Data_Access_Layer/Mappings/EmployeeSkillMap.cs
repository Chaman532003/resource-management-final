using AutoMapper;
using ResourceManagement.Data_Access_Layer.DTOs;
using ResourceManagement.Data_Access_Layer.Models;

namespace ResourceManagement.Data_Access_Layer.Mappings
{
    public class EmployeeSkillMap : Profile
    {
        public EmployeeSkillMap()
        {
            // Model → DTO
            CreateMap<EmployeeSkill, EmployeeSkillDto>()
                .ForMember(dest => dest.EmployeeName, opt => opt.MapFrom(src => src.Employee.Name))
                .ForMember(dest => dest.SkillName, opt => opt.MapFrom(src => src.Skill.SkillName))
                .ForMember(dest => dest.VerifiedByName, opt => opt.MapFrom(src => src.VerifiedByNavigation != null ? src.VerifiedByNavigation.Name : null));

            // DTO → Model
            CreateMap<EmployeeSkillDto, EmployeeSkill>()
                .ForMember(dest => dest.Employee, opt => opt.Ignore())
                .ForMember(dest => dest.Skill, opt => opt.Ignore())
                .ForMember(dest => dest.VerifiedByNavigation, opt => opt.Ignore());
        }
    }
}
