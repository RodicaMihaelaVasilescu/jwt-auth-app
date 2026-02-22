using JwtAuthApp.Models;

namespace JwtAuthApp.Repositories.IRepositories
{
    public interface IUserRepository
    {
        Task<UserModel?> Get(string username);
        Task Post(UserModel user);
    }
}
