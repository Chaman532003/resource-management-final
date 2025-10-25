using AutoMapper;
using ResourceManagement.Data_Access_Layer.DTOs;
using ResourceManagement.Data_Access_Layer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ResourceManagement.Data_Access_Layer.Mappings
{
    public class InternPerformanceMap:Profile
    {
        public InternPerformanceMap()
        {
            CreateMap<InternPerformance, InternPerformanceDTO>()
               .ForMember(dest => dest.InternName, opt => opt.MapFrom(src => src.Intern.Name))
               .ForMember(dest => dest.EvaluatorName, opt => opt.MapFrom(src => src.EvaluatedByNavigation != null ? src.EvaluatedByNavigation.Name : null))
               .ForMember(dest => dest.EvaluationDate, opt => opt.MapFrom(src => src.EvaluationDate.HasValue ? src.EvaluationDate.Value.ToDateTime(TimeOnly.MinValue) : (DateTime?)null));

            CreateMap<InternPerformanceDTO, InternPerformance>()
                .ForMember(dest => dest.Intern, opt => opt.Ignore())
                .ForMember(dest => dest.EvaluatedByNavigation, opt => opt.Ignore());
        }

    }
}
