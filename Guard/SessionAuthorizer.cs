using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Bariwala.Guard
{
    // [SessionAuthorizer]                 -> any logged in user
    // [SessionAuthorizer("Owner")]        -> only owners
    // [SessionAuthorizer("Owner","Admin")] -> owners and admins
    public class SessionAuthorizer : Attribute, IAuthorizationFilter
    {
        private readonly string[] _roles;
        public SessionAuthorizer(params string[] roles)
        {
            _roles = roles;
        }

        public void OnAuthorization(AuthorizationFilterContext context)
        {
            var session = context.HttpContext.Session;

            // Authentication: is someone logged in?
            if (session.GetInt32("UserId") == null)
            {
                context.Result = new JsonResult(new { message = "Please login first" }) { StatusCode = 401 };
                return;
            }

            // Authorization: does the user have the right role?
            var role = session.GetString("Role");
            if (_roles.Length > 0 && !_roles.Contains(role))
            {
                context.Result = new JsonResult(new { message = "You do not have permission" }) { StatusCode = 403 };
            }
        }
    }
}
