using NUnit.Framework;
using SafeVault.Core.Services;
using SafeVault.Core.Models;

namespace SafeVault.Tests
{
    [TestFixture]
    public class TestAuthorization
    {
        private AuthorizationService _authZService;

        [SetUp]
        public void Setup()
        {
            _authZService = new AuthorizationService();
        }

        [Test]
        public void TestAdminAccess()
        {
            var adminUser = new User { Username = "admin", Role = "Admin" };

            bool isAuthorized = _authZService.IsAuthorized(adminUser, "Admin");
            bool canAccessPanel = _authZService.CanAccessAdminPanel(adminUser);

            Assert.That(isAuthorized, Is.True);
            Assert.That(canAccessPanel, Is.True);
        }

        [Test]
        public void TestUserAccessDeniedToAdmin()
        {
            var regularUser = new User { Username = "user", Role = "User" };

            bool isAuthorizedForAdmin = _authZService.IsAuthorized(regularUser, "Admin");
            bool canAccessPanel = _authZService.CanAccessAdminPanel(regularUser);

            Assert.That(isAuthorizedForAdmin, Is.False, "Regular user should not have Admin access");
            Assert.That(canAccessPanel, Is.False, "Regular user should not access Admin Panel");
        }

        [Test]
        public void TestAuthorizedForOwnRole()
        {
             var regularUser = new User { Username = "user", Role = "User" };
             
             bool isAuthorized = _authZService.IsAuthorized(regularUser, "User");
             Assert.That(isAuthorized, Is.True);
        }
    }
}
