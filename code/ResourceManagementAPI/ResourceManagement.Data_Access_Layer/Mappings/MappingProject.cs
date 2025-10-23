using AutoMapper;
using ResourceManagement.Data_Access_Layer.DTOs;
using ResourceManagement.Data_Access_Layer.Models;

namespace ResourceManagementAPI.Data_Access_Layer.Mappings
{
    public class MappingProject : Profile
    {
        public MappingProject()
        {
            CreateMap<Project, ProjectDto>()
                .ForMember(dest => dest.DeptName, opt => opt.MapFrom(src => src.Dept != null ? src.Dept.DeptName : null))
                .ForMember(dest => dest.ManagerName, opt => opt.MapFrom(src => src.Manager != null ? src.Manager.Name : null));

            CreateMap<ProjectDto, Project>()
                .ForMember(dest => dest.Dept, opt => opt.Ignore())
                .ForMember(dest => dest.Manager, opt => opt.Ignore())
                .ForMember(dest => dest.ProjectAssignments, opt => opt.Ignore())
                .ForMember(dest => dest.Tasks, opt => opt.Ignore())
                .ForMember(dest => dest.Timesheets, opt => opt.Ignore());
        }
    }
}
