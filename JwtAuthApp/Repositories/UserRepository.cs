using JwtAuthApp.Models;
using JwtAuthApp.Repositories.IRepositories;

namespace JwtAuthApp.Repositories
{
    public class UserRepository : IUserRepository
    {
        private List<UserModel> _users = new List<UserModel>();

        public async Task<UserModel?> Get(string username)
        {
            return _users.FirstOrDefault(x => x.Username == username);
        }

        public async Task Post(UserModel user)
        {
            _users.Add(user);
        }
    }
}
