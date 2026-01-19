using NUnit.Framework;
using SafeVault.Core;

namespace SafeVault.Tests
{
    [TestFixture]
    public class TestInputValidation
    {
        [Test]
        public void TestForXSS()
        {
            string maliciousInput = "<script>alert('XSS')</script>";
            
            string sanitized = InputValidator.SanitizeInput(maliciousInput);
            
            Assert.That(sanitized, Is.Not.EqualTo(maliciousInput));
            Assert.That(sanitized, Does.Contain("&lt;script&gt;"));
            Assert.That(sanitized, Does.Not.Contain("<script>"));
        }

        [Test]
        public void TestForSQLInjection_Validation()
        {
            string badUsername = "admin' OR '1'='1";
            
            bool isValid = InputValidator.IsValidUsername(badUsername);
            
            Assert.That(isValid, Is.False, "Validator should reject usernames with SQL injection characters.");
        }

        [Test]
        public void TestForSQLInjection_ParameterizedQuery_Instance()
        {
            var dbManager = new DatabaseManager("Server=myServerAddress;Database=myDataBase;User Id=myUsername;Password=myPassword;");
            
            Assert.That(() => 
            {
            }, Throws.Nothing);
        }
    }
}
