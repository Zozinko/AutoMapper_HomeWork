using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using WebApiAutoMapper.Models;
using WebApiAutoMapper.DTO;

namespace WebApiAutoMapper.Controllers
{
    [ApiController]
    [Route("api/users")]
    public class UsersController : ControllerBase
    {
        private readonly IMapper _mapper;

        public UsersController(IMapper mapper)
        {
            _mapper = mapper;
        }

        [HttpGet]
        public ActionResult<UserDto> GetUser()
        {
            // как будто пришло из БД>
            var userEntity = new UserEntity
            {
                Id = 1,
                Name = "Николай",
                Email = "test@mail.com",
                PasswordHash = "123456"
            };

            // AutoMapper
            var userDto = _mapper.Map<UserDto>(userEntity);

            return Ok(userDto);
        }
    }
}