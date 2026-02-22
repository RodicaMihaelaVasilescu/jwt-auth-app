using JwtAuthApp.Models;
using JwtAuthApp.Repositories.IRepositories;
using JwtAuthApp.Services.IServices;

namespace JwtAuthApp.Services
{
    public class UserService : IUserService
    {
        private IUserRepository _userRepository;

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<UserModel?> GetUser(string username)
        {
            return await _userRepository.Get(username);
        }

        public async Task CreateUser(UserModel newUser)
        {
            await _userRepository.Post(newUser);
        }
    }
}
