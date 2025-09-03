using ResourceManagementAPI.Models;

namespace ResourceManagementAPI.Interface
{
    public interface ISignUp
    {
        Task<IEnumerable<User>> GetUsers();
        Task<User> AddUser(User user);
        Task<User> UpdateUser(User user);  
        
        //Admin can delete
        Task<User> DeleteUser(User user);

    }
}
