using Microsoft.AspNetCore.Identity;
namespace JwtAuthApp.Handlers
{
    public class PasswordHashHandler
    {
        private static readonly PasswordHasher<object> _hasher =
            new PasswordHasher<object>();

        public static string HashPassword(string password)
        {
            if (string.IsNullOrWhiteSpace(password))
                throw new ArgumentException("Password cannot be empty.");

            return _hasher.HashPassword(null!, password);
        }

        public static bool VerifyPassword(string password, object value)
        {
            if (value is not string storedHash || string.IsNullOrWhiteSpace(password))
                return false;

            var result = _hasher.VerifyHashedPassword(
                null!,
                storedHash,
                password);

            return result == PasswordVerificationResult.Success ||
                   result == PasswordVerificationResult.SuccessRehashNeeded;
        }
    }
}