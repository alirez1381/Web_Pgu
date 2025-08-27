using System.Collections.Generic;

namespace JobPortal.Helpers
{
    public static class RoleRedirectHelper
    {
        public static string GetRedirectUrlByRoles(IList<string> roles)
        {
            if (roles == null || roles.Count == 0)
                return "/";

            if (roles.Contains("Admin"))
                return "/Admin/Dashboard";

            if (roles.Contains("Employer"))
                return "/Employer/Dashboard";

            if (roles.Contains("Seeker"))
                return "/Seeker/Dashboard";

            return "/"; // fallback
        }
    }
}
