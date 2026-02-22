using Microsoft.IdentityModel.Tokens;
using JwtAuthApp.Handlers;
using JwtAuthApp.Models;
using JwtAuthApp.Services.IServices;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace JwtAuthApp.Services
{
    public class JwtService
    {
        private IConfiguration _configuration;
        private IUserService _userService;

        public JwtService(IUserService userService, IConfiguration configuration)
        {
            _configuration = configuration;
            _userService = userService;
        }

        public async Task<LoginResponseModel?> Authenticate(LoginRequestModel request)
        {
            if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password))
                return null;

            var userAccount = await _userService.GetUser(request.Username);

            if (userAccount is null ||
                !PasswordHashHandler.VerifyPassword(request.Password, userAccount.Password!))
                return null;

            var issuer = _configuration["JwtConfig:Issuer"];
            var audience = _configuration["JwtConfig:Audience"];
            var key = Environment.GetEnvironmentVariable("JWT_SECRET");
            var tokenValidityMins = _configuration.GetValue<int>("JwtConfig:TokenValidityMins");
            var tokenExpiryTimeStamp = DateTime.UtcNow.AddMinutes(tokenValidityMins);

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(JwtRegisteredClaimNames.Name, request.Username)
                }),
                Expires = tokenExpiryTimeStamp,
                Issuer = issuer,
                Audience = audience,
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(Encoding.ASCII.GetBytes(key)),
                    SecurityAlgorithms.HmacSha512Signature),
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var securityToken = tokenHandler.CreateToken(tokenDescriptor);
            var accessToken = tokenHandler.WriteToken(securityToken);

            return new LoginResponseModel
            {
                AccessToken = accessToken,
                Username = request.Username,
                ExpiresIn = (int)tokenExpiryTimeStamp.Subtract(DateTime.UtcNow).TotalSeconds
            };
        }

        public async Task<bool> Register(LoginRequestModel request)
        {
            if (string.IsNullOrWhiteSpace(request.Username) ||
                string.IsNullOrWhiteSpace(request.Password))
                return false;

            var users = await _userService.GetUser(request.Username);

            // Check if username already exists
            if (users != null)
                return false;

            // Hash password
            var hashedPassword = PasswordHashHandler.HashPassword(request.Password);

            // Create new user model (adjust to your actual User model)
            var newUser = new UserModel
            {
                Username = request.Username,
                Password = hashedPassword
            };

            await _userService.CreateUser(newUser);

            return true;
        }

    }
}
