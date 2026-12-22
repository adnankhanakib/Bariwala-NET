using System.Security.Claims;
using Bariwala.API.Auth;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Bariwala.API.Filters
{
    // Module 10: a custom authorization filter.
    //   [CustomAuthorize]                    any signed-in user
    //   [CustomAuthorize("admin", "owner")]  only these roles
    // An API returns JSON 401/403 instead of redirecting to a login page.
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
    public class CustomAuthorizeAttribute : Attribute, IAuthorizationFilter
    {
        private readonly string[] _roles;

        public CustomAuthorizeAttribute(params string[] roles)
        {
            _roles = roles;
        }

        public void OnAuthorization(AuthorizationFilterContext context)
        {
            var http = context.HttpContext;
            var user = http.User;

            // 1. Is the user authenticated? (UseAuthentication read the login cookie)
            if (user.Identity?.IsAuthenticated != true)
            {
                context.Result = Error(401, "Please log in first");
                return;
            }

            // The session can expire or be lost on restart while the cookie is still valid,
            // so rebuild it from the cookie's claims when needed.
            if (http.Session.GetInt32(SessionKeys.UserId) == null
                && int.TryParse(user.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
            {
                http.Session.SetInt32(SessionKeys.UserId, userId);
                http.Session.SetString(SessionKeys.UserRole, user.FindFirstValue(ClaimTypes.Role) ?? "");
                http.Session.SetString(SessionKeys.UserName, user.FindFirstValue(ClaimTypes.Name) ?? "");
            }

            // 2. Does the role match? The role claim inside the protected cookie is the
            //    source of truth (the slides' advice); the session copy is only a convenience.
            if (_roles.Length > 0 && !_roles.Any(role => user.IsInRole(role)))
            {
                context.Result = Error(403, $"Only {string.Join(" or ", _roles)} users can do this");
            }
        }

        private static ObjectResult Error(int statusCode, string message)
        {
            return new ObjectResult(new { statusCode, message }) { StatusCode = statusCode };
        }
    }
}
