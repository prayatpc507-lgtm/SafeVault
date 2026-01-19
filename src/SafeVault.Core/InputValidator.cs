using System;
using System.Text.RegularExpressions;
using System.Net;

namespace SafeVault.Core
{
    public class InputValidator
    {
        public static string SanitizeInput(string input)
        {
            if (string.IsNullOrEmpty(input)) return string.Empty;
            return WebUtility.HtmlEncode(input);
        }

        public static bool IsValidUsername(string username)
        {
            if (string.IsNullOrEmpty(username)) return false;
            
            return Regex.IsMatch(username, @"^[a-zA-Z0-9_]+$");
        }

        public static bool IsValidEmail(string email)
        {
            if (string.IsNullOrEmpty(email)) return false;
            return Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        }
    }
}
