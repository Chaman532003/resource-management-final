using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using ResourceManagement.Business_logic_layer.Interfaces;
using ResourceManagement.Data_Access_Layer.DTOs;
using System.Linq;
using ResourceManagement.Data_Access_Layer.Models;
using System.Threading.Tasks;


namespace ResourceManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoginController : ControllerBase
    {
        private readonly ILoginService _loginService;

        public LoginController(ILoginService loginService)
        {
            _loginService = loginService;

        }
        public LoginController(ILoginService loginService, IMapper mapper, IEmailService emailService)
        {
            _loginService = loginService;
           

        }

        [HttpGet]
        public async Task<IActionResult> GetAllUsers()
        {
            var users = await _loginService.GetAllUsers();
            return Ok(users);
        }

        [HttpGet("login-by-id")]
        public async Task<IActionResult> GetUserById([FromBody] GenericArgument arg)
        {
            var user = await _loginService.GetUserById(arg.argument);
            if (user == null)
                return NotFound($"User with ID {arg.argument} not found.");

            return Ok(user);
        }

        [HttpPost]
        public async Task<IActionResult> AddUser([FromBody] UserDto userDto)
        {
            if (userDto == null)
                return BadRequest("Invalid user data.");


            var addedUser = await _loginService.AddUser(userDto);
            return CreatedAtAction(nameof(GetUserById), new { id = addedUser.UserId }, addedUser);

 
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

            return Ok(matchedUser);
        }

        [HttpPut("login")]
        public async Task<IActionResult> UpdateUser([FromBody] UserLoginDto loginDto)
        {
            var updatedUser = await _loginService.UpdateUser(loginDto);
            if (updatedUser == null)
                return NotFound($"User with ID {loginDto.EmpId} not found.");

           
            return Ok(updatedUser);
        }

        [HttpDelete("login")]
        public async Task<IActionResult> DeleteUser([FromBody] GenericArgument arg)
        {
            var deleted = await _loginService.DeleteUser(arg.argument);
            if (!deleted)
                return NotFound($"User with ID {arg.argument} not found.");

            return Ok($"User with ID {arg.argument} deleted successfully.");
        }
    }
}
