using AutoMapper;
using ResourceManagement.Data_Access_Layer.DTOs;
using ResourceManagement.Data_Access_Layer.Models;


namespace ResourceManagement.Data_Access_Layer.Mappings
{
    public class MapDto : Profile
    {
        public MapDto()
        {
            CreateMap<Holiday, HolidayDto>().ReverseMap();
            CreateMap<Alert, AlertsDto>().ReverseMap();
            CreateMap<ProjectAssignment, ProjectAssignmentDto>().ReverseMap();
            CreateMap<Timesheet, TimeSheetDto>().ReverseMap();
            CreateMap<EmployeePerformance, EmployeePerformanceDto>().ReverseMap();
        }
        
    }
}
