using NUnit.Framework;
using SafeVault.Core;
using SafeVault.Core.Services;
using System;

namespace SafeVault.Tests
{
    [TestFixture]
    public class TestSecurityHardening
    {
        [Test]
        public void TestAllowlistValidation_RejectsObscureCharacters()
        {            
            string inputWithHash = "admin#";
            string inputWithParens = "admin(1=1)";

            Assert.That(InputValidator.IsValidUsername(inputWithHash), Is.False, "Allowlist should reject #");
            Assert.That(InputValidator.IsValidUsername(inputWithParens), Is.False, "Allowlist should reject parentheses");
        }

        [Test]
        public void TestAllowlistValidation_AcceptsValidUsernames()
        {
            Assert.That(InputValidator.IsValidUsername("ValidUser123"), Is.True);
            Assert.That(InputValidator.IsValidUsername("user_name"), Is.True);
        }

        [Test]
        public void TestRoleValidation_PreventsPrivilegeEscalation()
        {
            var dbManager = new DatabaseManager("Server=dummy;Database=dummy;User Id=dummy;Password=dummy;");
            var authService = new AuthenticationService(dbManager);

            Assert.Throws<ArgumentException>(() => 
            {
                authService.Register("hacker", "password", "SuperAdmin", "hacker@test.com");
            }, "Register should throw ArgumentException for invalid roles");

            Assert.DoesNotThrow(() => 
            {
                
                try 
                {
                   authService.Register("validUser", "password", "User", "test@test.com");
                }
                catch(Exception ex)
                {
                    if (ex is ArgumentException) throw; 
                }
            });
        }
    }
}
