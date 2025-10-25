//using ResourceManagement.Data_Access_Layer.Models;
//using ResourceManagement.Data_Access_Layer.Repositories;
//using ResourceManagement.Business_logic_layer.Interfaces;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
//using ResourceManagement.Data_Access_Layer.Interfaces;

//namespace ResourceManagement.Business_logic_layer.Services
//{
//    public class LoginService : ILoginService
//    {
//        private readonly ILoginRepository _loginRepository;

//        public LoginService(ILoginRepository loginRepository)
//        {
//            _loginRepository = loginRepository;
//        }

//        public async Task<User> AddUser(User user)
//        {
//            return await _loginRepository.AddUser(user);

//        }

//        public async Task<bool> DeleteUser(string id)
//        {
//            return await _loginRepository.DeleteUser(id);
//        }

//        public async Task<IEnumerable<User>> GetAllUsers()
//        {
//            return await _loginRepository.GetAllUsers();
//        }

//        public async Task<User> GetUserById(string id)
//        {
//            return await _loginRepository.GetUserById(id);
//        }

//        public async Task<User> UpdateUser(string id, User user)
//        {
//            return await _loginRepository.UpdateUser(id, user);
//        }
//    }
//}
