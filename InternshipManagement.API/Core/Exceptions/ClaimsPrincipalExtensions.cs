using System;
using System.Linq;
using System.Security.Claims;

namespace InternshipManagement.API.Extensions
{
    public static class ClaimsPrincipalExtensions
    {
        public static int GetUserId(this ClaimsPrincipal principal)
        {
            if (principal == null)
                throw new ArgumentNullException(nameof(principal));
                
            var claim = principal.FindFirst(ClaimTypes.NameIdentifier);
            return claim != null ? Convert.ToInt32(claim.Value) : 0;
        }

        public static string GetUserType(this ClaimsPrincipal principal)
        {
            if (principal == null)
                throw new ArgumentNullException(nameof(principal));
                
            var claim = principal.FindFirst(ClaimTypes.Role);
            return claim?.Value ?? string.Empty;
        }

        public static bool IsAdmin(this ClaimsPrincipal principal)
        {
            return principal.GetUserType().Equals("admin", StringComparison.OrdinalIgnoreCase);
        }

        public static bool IsTeacher(this ClaimsPrincipal principal)
        {
            return principal.GetUserType().Equals("teacher", StringComparison.OrdinalIgnoreCase);
        }

        public static bool IsSupervisor(this ClaimsPrincipal principal)
        {
            return principal.GetUserType().Equals("supervisor", StringComparison.OrdinalIgnoreCase);
        }

        public static bool IsStudent(this ClaimsPrincipal principal)
        {
            return principal.GetUserType().Equals("student", StringComparison.OrdinalIgnoreCase);
        }
    }
}