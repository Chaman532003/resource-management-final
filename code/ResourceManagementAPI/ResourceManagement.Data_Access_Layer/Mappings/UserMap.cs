using AutoMapper;
using ResourceManagement.Data_Access_Layer.DTOs;
using ResourceManagement.Data_Access_Layer.Models;

namespace ResourceManagement.Data_Access_Layer.Mappings
{
    public class UserMap : Profile
    {
        public UserMap()
        {
            
            CreateMap<User, UserDto>().ReverseMap();

           
            CreateMap<User, UserLoginDto>().ReverseMap();
        }
    }
}
