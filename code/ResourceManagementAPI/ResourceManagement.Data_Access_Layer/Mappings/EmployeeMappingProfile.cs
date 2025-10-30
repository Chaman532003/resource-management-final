using AutoMapper;
using ResourceManagement.Data_Access_Layer.DTOs;
using ResourceManagement.Data_Access_Layer.Models;

namespace ResourceManagement.Data_Access_Layer.Mappings
{
    public class EmployeeMappingProfile : Profile
    {
        public EmployeeMappingProfile()
        {
            CreateMap<Employee, EmployeeProfileDto>()
                .ForMember(dest => dest.DeptName, opt => opt.MapFrom(src => src.Dept!.DeptName))
                .ForMember(dest => dest.RoleName, opt => opt.MapFrom(src => src.Role!.RoleName));

            CreateMap<EmployeeProfileDto, Employee>()
                .ForMember(dest => dest.Dept, opt => opt.Ignore())
                .ForMember(dest => dest.Role, opt => opt.Ignore());

            CreateMap<Payroll, PayrollDto>()
                .ForMember(dest => dest.EmployeeName, opt => opt.MapFrom(src => src.Employee!.Name))
                .ForMember(dest => dest.ProcessedByName, opt => opt.MapFrom(src => src.ProcessedByNavigation != null ? src.ProcessedByNavigation.Name : null));
            
            CreateMap<PayrollDto, Payroll>()
                .ForMember(dest => dest.Employee, opt => opt.Ignore())
                .ForMember(dest => dest.ProcessedByNavigation, opt => opt.Ignore());
            
            CreateMap<EmployeeSkill, SkillDto>()
                .ForMember(dest => dest.SkillName, opt => opt.MapFrom(src => src.Skill!.SkillName))
                .ForMember(dest => dest.Category, opt => opt.MapFrom(src => src.Skill!.Category))
                .ForMember(dest => dest.HasCertification, opt => opt.MapFrom(src => src.CertificationPdf != null));
        }
    }
}