using AutoMapper;
using ResourceManagement.Data_Access_Layer.DTOs;
using ResourceManagement.Data_Access_Layer.Models;

namespace ResourceManagement.Data_Access_Layer.Mappings
{
    public class LeaveRequestMap : Profile
    {
        public LeaveRequestMap()
        {
            CreateMap<LeaveRequest, LeaveRequestDto>()
                .ForMember(dest => dest.EmployeeName, opt => opt.MapFrom(src => src.Employee.Name))
                .ForMember(dest => dest.ApprovedByName, opt => opt.MapFrom(src => src.ApprovedByNavigation != null ? src.ApprovedByNavigation.Name : null));

            CreateMap<LeaveRequestDto, LeaveRequest>()
                .ForMember(dest => dest.Employee, opt => opt.Ignore())
                .ForMember(dest => dest.ApprovedByNavigation, opt => opt.Ignore());
        }
    }
}