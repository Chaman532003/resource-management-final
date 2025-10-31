using ResourceManagement.Data_Access_Layer.DTOs;

namespace ResourceManagement.Business_logic_layer.Interfaces
{
    public interface ILoginService
    {
        Task<IEnumerable<UserDto>> GetAllUsers();
        Task<UserDto> GetUserById(string id);
        Task<UserDto> AddUser(UserDto userDto);
        Task<UserDto> UpdateUser(UserLoginDto loginDto);
        Task<bool> DeleteUser(string id);

        Task<UserDto?> ValidateUserAsync(string empId, string plainPassword);
    }
}
