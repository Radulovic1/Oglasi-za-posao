using System.Security.Claims;
using Microsoft.AspNetCore.Http;

namespace BusinessLayer.Impl
{
    internal static class SecurityHelper
    {
        public static bool IsAuthenticated(IHttpContextAccessor accessor)
            => accessor.HttpContext?.User?.Identity?.IsAuthenticated == true;

        public static int? GetUserId(IHttpContextAccessor accessor)
        {
            var user = accessor.HttpContext?.User;
            if (user == null) return null;

            var idClaim = user.FindFirst(ClaimTypes.NameIdentifier);
            if (idClaim == null) return null;

            return int.TryParse(idClaim.Value, out var id) ? id : null;
        }

        public static bool IsInRole(IHttpContextAccessor accessor, string role)
        {
            var user = accessor.HttpContext?.User;
            if (user == null) return false;

            if (!IsAuthenticated(accessor)) return false;

            return user.IsInRole(role);
        }

        public static void EnsureAuthenticated(IHttpContextAccessor accessor)
        {
            if (!IsAuthenticated(accessor))
                throw new UnauthorizedAccessException("Korisnik nije prijavljen.");
        }

        public static void EnsureRole(IHttpContextAccessor accessor, params string[] roles)
        {
            EnsureAuthenticated(accessor);

            foreach (var r in roles)
            {
                if (IsInRole(accessor, r))
                    return;
            }

            throw new UnauthorizedAccessException("Nemate potrebna prava za ovu akciju.");
        }
    }
}
