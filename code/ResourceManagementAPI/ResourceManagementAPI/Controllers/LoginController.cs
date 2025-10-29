using Microsoft.AspNetCore.Mvc;
using ResourceManagement.Business_logic_layer.Interfaces;
using ResourceManagement.Data_Access_Layer.DTOs;
using ResourceManagement.Data_Access_Layer.Models;
using AutoMapper;

namespace ResourceManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoginController : ControllerBase
    {
        private readonly ILoginService _loginService;
        private readonly IMapper _mapper;

        public LoginController(ILoginService loginService, IMapper mapper)
        {
            _loginService = loginService;
            _mapper = mapper;
        }

        
        [HttpGet]
        public async Task<IActionResult> GetAllUsers()
        {
            var users = await _loginService.GetAllUsers();
            var dtoList = _mapper.Map<IEnumerable<UserDto>>(users);
            return Ok(dtoList);
        }

        [HttpGet("login-by-id")]
        public async Task<IActionResult> GetUserById(GenericArgument arg)
        {
            var user = await _loginService.GetUserById(arg.argument);
            if (user == null)
                return NotFound($"User with ID {arg.argument} not found.");

            var dto = _mapper.Map<UserDto>(user);
            return Ok(dto);
        }

        [HttpPost]
        public async Task<IActionResult> AddUser([FromBody] UserDto userDto)
        {
            if (userDto == null)
                return BadRequest("Invalid user data.");

            var user = _mapper.Map<User>(userDto);
            var addedUser = await _loginService.AddUser(user);
            var dto = _mapper.Map<UserDto>(addedUser);

            return CreatedAtAction(nameof(GetUserById), new { id = dto.UserId }, dto);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] UserLoginDto loginDto)
        {
            if (loginDto == null)
                return BadRequest("Invalid login request.");

            var users = await _loginService.GetAllUsers();
            var matchedUser = users.FirstOrDefault(u =>
                (u.Email == loginDto.Email || u.EmpId == loginDto.EmpId)
                && u.Password == loginDto.Password);

            if (matchedUser == null)
                return Unauthorized("Invalid credentials.");

            var dto = _mapper.Map<UserDto>(matchedUser);
            return Ok(dto);
        }

      
        [HttpPut("login")]
        public async Task<IActionResult> UpdateUser([FromBody] UserLoginDto loginDto)
        {
            if (loginDto == null)
                return BadRequest("Invalid user data.");

            var user = await _loginService.GetUserById(loginDto.EmpId);
            if (user == null)
                return NotFound($"User with ID {loginDto.EmpId} not found.");

            // Update password
            user.Password = loginDto.Password;

            var updatedUser = await _loginService.UpdateUser(user);
            var dto = _mapper.Map<UserDto>(updatedUser);

            return Ok(dto);
        }

        
        [HttpDelete("login")]
        public async Task<IActionResult> DeleteUser(GenericArgument arg)
        {
            var deleted = await _loginService.DeleteUser(arg.argument);
            if (!deleted)
                return NotFound($"User with ID {arg.argument} not found.");

            return Ok($"User with ID {arg.argument} deleted successfully.");

        }
    }
}
