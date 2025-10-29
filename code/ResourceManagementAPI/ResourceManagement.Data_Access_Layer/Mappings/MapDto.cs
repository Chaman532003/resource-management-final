using AutoMapper;
using ResourceManagement.Data_Access_Layer.DTOs;
using ResourceManagement.Data_Access_Layer.Models;


namespace ResourceManagement.Data_Access_Layer.Mappings
{
    public class MapDto : Profile
    {
        public MapDto()
        {
            CreateMap<HolidayDto, Holiday>()
            .ForAllMembers(opts =>opts.Condition((src, dest, srcMember) =>
            srcMember != null &&!(srcMember is string str && string.IsNullOrWhiteSpace(str))));


            CreateMap<Alert, AlertsDto>().ReverseMap();

            CreateMap<ProjectAssignmentDto, ProjectAssignment>()
            .ForAllMembers(opts =>opts.Condition((src, dest, srcMember) =>
            srcMember != null && !(srcMember is string str && string.IsNullOrWhiteSpace(str))));

            CreateMap<TimeSheetDto, Timesheet>()
            .ForAllMembers(opts => opts.Condition((src, dest, srcMember) =>
            srcMember != null && !(srcMember is string str && string.IsNullOrWhiteSpace(str))));

            CreateMap<EmployeePerformanceDto, EmployeePerformance>()
            .ForAllMembers(opts =>opts.Condition((src, dest, srcMember) =>
            srcMember != null && !(srcMember is string str && string.IsNullOrWhiteSpace(str))));
        }
        
    }
}
