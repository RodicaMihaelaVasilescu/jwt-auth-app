using JwtAuthApp.Models;

namespace JwtAuthApp.Services.IServices
{
    public interface IUserService
    {
        Task<UserModel?> GetUser(string username);
        Task CreateUser(UserModel newUser);
    }
}
