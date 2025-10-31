using AutoMapper;
using ResourceManagement.Business_logic_layer.Interfaces;
using ResourceManagement.Business_logic_layer.Security;
using ResourceManagement.Data_Access_Layer.DTOs;
using ResourceManagement.Data_Access_Layer.Interfaces;
using ResourceManagement.Data_Access_Layer.Models;

namespace ResourceManagement.Business_logic_layer.Services
{
    public class LoginService : ILoginService
    {
        private readonly ILoginRepository _loginRepository;
        private readonly IMapper _mapper;

        public LoginService(ILoginRepository loginRepository, IMapper mapper)
        {
            _loginRepository = loginRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<UserDto>> GetAllUsers()
        {
            var users = await _loginRepository.GetAllUsers();
            return _mapper.Map<IEnumerable<UserDto>>(users);
        }

        public async Task<UserDto> GetUserById(string id)
        {
            var user = await _loginRepository.GetUserById(id);
            return _mapper.Map<UserDto>(user);
        }

        public async Task<UserDto> AddUser(UserDto userDto)
        {
            var user = _mapper.Map<User>(userDto);

          
            user.Password = PasswordHasher.HashPassword(userDto.Password);

            var addedUser = await _loginRepository.AddUser(user);
            return _mapper.Map<UserDto>(addedUser);
        }

        public async Task<UserDto> UpdateUser(UserLoginDto loginDto)
        {
            var user = await _loginRepository.GetUserById(loginDto.EmpId);
            if (user == null)
                return null!;

            user.Password = PasswordHasher.HashPassword(loginDto.Password);

            var updatedUser = await _loginRepository.UpdateUser(user);
            return _mapper.Map<UserDto>(updatedUser);
        }

        public async Task<bool> DeleteUser(string id)
        {
            return await _loginRepository.DeleteUser(id);
        }

     
        public async Task<UserDto?> ValidateUserAsync(string empId, string plainPassword)
        {
            var user = await _loginRepository.GetUserById(empId);
            if (user == null)
                return null;

            bool isValid = PasswordHasher.VerifyPassword(plainPassword, user.Password);
            if (!isValid)
                return null;

            return _mapper.Map<UserDto>(user);
        }
    }
}
