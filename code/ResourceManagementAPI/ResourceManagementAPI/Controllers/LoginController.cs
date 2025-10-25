using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ResourceManagement.Business_logic_layer.Interfaces;
using ResourceManagement.Data_Access_Layer.Models;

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

        [HttpGet("{id}")]

        public async Task<IActionResult> GetUserById(string id)
        {
            var users = await _loginService.GetUserById(id);
            return Ok(users);
        }

        [HttpPost]

        public async Task<IActionResult> AddUser(User user)
        {
            var users = await _loginService.AddUser(user);
            return Ok(users);
        }

        [HttpPut("{id}")]

        public async Task<IActionResult> UpdateUser(string id, User user)
        {
            var users = await _loginService.UpdateUser(id, user);
            return Ok(users);
        }

        [HttpDelete("{id}")]

        public async Task<IActionResult> DeleteUser(string id)
        {
            var users = await _loginService.DeleteUser(id);
            return Ok(users);
        }

    }
}
