using SafeVault.Core.Models;

namespace SafeVault.Core.Services
{
    public class AuthorizationService
    {
        public bool IsAuthorized(User user, string requiredRole)
        {
            if (user == null) return false;

            // Simple Role-Based Access Control logic
            // In a more complex system, this might involve checking a hierarchy or permissions table.
            if (user.Role == "Admin")
            {
                // Admin typically has access to everything
                return true;
            }

            // Otherwise, check for exact role match
            return user.Role == requiredRole;
        }

        public bool CanAccessAdminPanel(User user)
        {
            return IsAuthorized(user, "Admin");
        }
    }
}
