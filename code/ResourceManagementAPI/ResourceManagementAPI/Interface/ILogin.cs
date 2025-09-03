using ResourceManagementAPI.Models;

namespace ResourceManagementAPI.Interface
{
    public interface ILogin
    {
        Task<User> Login(User user);
    }
}
