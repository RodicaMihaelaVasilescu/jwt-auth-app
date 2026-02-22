namespace JwtAuthApp.Models
{
    public class UserModel
    {
        public string? Username { get; set; }
        public string? Password { get; internal set; }
    }
}
