using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using AutoMapper;
using ResourceManagement.Data_Access_Layer.DTOs;
using ResourceManagement.Data_Access_Layer.Models;

namespace ResourceManagement.Data_Access_Layer.Mappings
{
    public class DepartmentMap : Profile
    {
        public DepartmentMap()
        {
            CreateMap<Department, DepartmentDTO>()
                .ForMember(dest => dest.EmployeeCount, opt => opt.MapFrom(src => src.Employees.Count))
                .ForMember(dest => dest.ProjectCount, opt => opt.MapFrom(src => src.Projects.Count));

            CreateMap<DepartmentDTO, Department>()
                .ForMember(dest => dest.Employees, opt => opt.Ignore())
                .ForMember(dest => dest.Projects, opt => opt.Ignore());
        }
    }
}

