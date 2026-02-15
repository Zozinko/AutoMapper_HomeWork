using AutoMapper;
using WebApiAutoMapper.Models;
using WebApiAutoMapper.DTO;

namespace WebApiAutoMapper.Mapping
{
    public class UserProfile : Profile
    {
        public UserProfile()
        {
            CreateMap<UserEntity, UserDto>();
        }
    }
}