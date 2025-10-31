using ResourceManagement.Data_Access_Layer.Models;

namespace ResourceManagement.Data_Access_Layer.Interfaces
{
    public interface ILoginRepository
    {
        Task<IEnumerable<User>> GetAllUsers();
        Task<User?> GetUserById(string id);
        Task<User> AddUser(User user);
        Task<User?> UpdateUser(User user);
        Task<bool> DeleteUser(string id);
        Task<User?> GetUserByEmpIdAsync(string empId);
    }
}
