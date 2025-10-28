using AutoMapper;
using ResourceManagement.Data_Access_Layer.DTOs;
using ResourceManagement.Data_Access_Layer.Models;


namespace ResourceManagement.Data_Access_Layer.Mappings
{
    public class MapDto : Profile
    {
        public MapDto()
        {
            CreateMap<Holiday, HolidayDto>();
            CreateMap<Alert, AlertsDto>();
            CreateMap<ProjectAssignment, ProjectAssignmentDto>();
            CreateMap<Timesheet, TimeSheetDto>().ReverseMap();
            CreateMap<EmployeePerformance, EmployeePerformanceDto>().ReverseMap();
        }
        
    }
}
