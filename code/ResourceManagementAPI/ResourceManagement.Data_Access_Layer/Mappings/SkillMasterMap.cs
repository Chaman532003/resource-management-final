using AutoMapper;
using ResourceManagement.Data_Access_Layer.DTOs;
using ResourceManagement.Data_Access_Layer.Models;

namespace ResourceManagement.Data_Access_Layer.Mappings
{
    public class SkillMasterMap : Profile
    {
        public SkillMasterMap()
        {
            // Model → DTO
            CreateMap<SkillMaster, SkillMasterDto>()
                .ForMember(dest => dest.SkillId, opt => opt.MapFrom(src => src.SkillId))
                .ForMember(dest => dest.SkillName, opt => opt.MapFrom(src => src.SkillName))
                .ForMember(dest => dest.Category, opt => opt.MapFrom(src => src.Category))
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => src.CreatedAt));

            // DTO → Model
            CreateMap<SkillMasterDto, SkillMaster>()
                .ForMember(dest => dest.EmployeeSkills, opt => opt.Ignore());
        }
    }
}
