using SafeVault.Core.Models;
using BCrypt.Net;

namespace SafeVault.Core.Services
{
    public class AuthenticationService
    {
        private readonly DatabaseManager _dbManager;

        public AuthenticationService(DatabaseManager dbManager)
        {
            _dbManager = dbManager;
        }

        public string HashPassword(string password)
        {
            return BCrypt.Net.BCrypt.HashPassword(password);
        }

        public bool VerifyPassword(string password, string hashedPassword)
        {
            return BCrypt.Net.BCrypt.Verify(password, hashedPassword);
        }

        public User Login(string username, string password)
        {
            var user = _dbManager.GetUserByUsername(username);
            
            if (user == null)
            {
                return null; 
            }

            if (VerifyPassword(password, user.PasswordHash))
            {
                return user; 
            }

            return null; 
        }

        public void Register(string username, string password, string role, string email)
        {
            if (role != "User" && role != "Admin")
            {
                throw new ArgumentException("Invalid role specified.");
            }

            string passwordHash = HashPassword(password);
            var newUser = new User
            {
                Username = username,
                PasswordHash = passwordHash,
                Role = role,
                Email = email
            };
            _dbManager.SaveUser(newUser);
        }
    }
}
