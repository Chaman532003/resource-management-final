using Microsoft.AspNetCore.Mvc;
using ResourceManagement.Business_logic_layer.Interfaces;
using ResourceManagement.Data_Access_Layer.DTOs;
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

     
        [HttpGet]
        public async Task<IActionResult> GetAllUsers()
        {
            var users = await _loginService.GetAllUsers();
            return Ok(users);
        }

       
        [HttpPost("get-by-id")]
        public async Task<IActionResult> GetUserById([FromBody] GenericArgument arg)
        {
            if (arg == null || string.IsNullOrWhiteSpace(arg.argument))
                return BadRequest("User ID is required.");

            var user = await _loginService.GetUserById(arg.argument);
            if (user == null)
                return NotFound($"User with ID {arg.argument} not found.");

            return Ok(user);
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] UserDto userDto)
        {
            if (userDto == null)
                return BadRequest("Invalid user data.");

            var addedUser = await _loginService.AddUser(userDto);
            return CreatedAtAction(nameof(GetUserById), new { id = addedUser.UserId }, addedUser);
        }

      
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] UserLoginDto loginDto)
        {
            if (loginDto == null || string.IsNullOrWhiteSpace(loginDto.EmpId) || string.IsNullOrWhiteSpace(loginDto.Password))
                return BadRequest("Employee ID and password are required.");

            var user = await _loginService.ValidateUserAsync(loginDto.EmpId, loginDto.Password);
            if (user == null)
                return Unauthorized("Invalid credentials.");

            return Ok(new
            {
                Message = "Login successful.",
                User = user
            });
        }

       
        [HttpPut("update")]
        public async Task<IActionResult> UpdateUser([FromBody] UserLoginDto loginDto)
        {
            var updatedUser = await _loginService.UpdateUser(loginDto);
            if (updatedUser == null)
                return NotFound($"User with ID {loginDto.EmpId} not found.");

            return Ok(updatedUser);
        }

        [HttpDelete("delete")]
        public async Task<IActionResult> DeleteUser([FromBody] GenericArgument arg)
        {
            if (arg == null || string.IsNullOrWhiteSpace(arg.argument))
                return BadRequest("User ID is required.");

            var deleted = await _loginService.DeleteUser(arg.argument);
            if (!deleted)
                return NotFound($"User with ID {arg.argument} not found.");

            return Ok($"User with ID {arg.argument} deleted successfully.");
        }
    }
}
