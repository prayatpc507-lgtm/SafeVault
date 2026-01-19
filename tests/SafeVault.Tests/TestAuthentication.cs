using NUnit.Framework;
using SafeVault.Core;
using SafeVault.Core.Services;
using SafeVault.Core.Models;

namespace SafeVault.Tests
{
    [TestFixture]
    public class TestAuthentication
    {
        private AuthenticationService _authService;
        private DatabaseManager _dbManager;

        [SetUp]
        public void Setup()
        {
            _dbManager = new DatabaseManager("Server=dummy;Database=dummy;");
            _authService = new AuthenticationService(_dbManager);
        }

        [Test]
        public void TestPasswordHashing()
        {
            string password = "SecurePassword123!";
            string hash = _authService.HashPassword(password);

            Assert.That(hash, Is.Not.EqualTo(password), "Password should be hashed");
            Assert.That(hash, Does.StartWith("$2"), "Hash should be a valid BCrypt string");
        }

        [Test]
        public void TestPasswordVerification()
        {
            string password = "SecurePassword123!";
            string hash = _authService.HashPassword(password);
            
            bool isMatch = _authService.VerifyPassword(password, hash);
            bool isNotMatch = _authService.VerifyPassword("WrongPassword", hash);

            Assert.That(isMatch, Is.True, "Password should match the hash");
            Assert.That(isNotMatch, Is.False, "Wrong password should not match");
        }
        
    }
}
