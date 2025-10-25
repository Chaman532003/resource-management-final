using ResourceManagement.Data_Access_Layer.Models;

namespace ResourceManagement.Business_logic_layer.Interfaces
{
    public interface ILoginService
    {
        Task<IEnumerable<User>> GetAllUsers();
        Task<User> GetUserById(string id);
        Task<User> AddUser(User user);
        Task<User> UpdateUser(string id, User user);
        Task<bool> DeleteUser(string id);
    }
}
