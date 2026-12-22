using System.Security.Claims;
using Bariwala.Common.Auth;
using Microsoft.AspNetCore.Mvc;

namespace Bariwala.API.Controllers
{
    [ApiController]
    public abstract class ApiControllerBase : ControllerBase
    {
        // The signed-in user, read from the login cookie's claims
        protected CurrentUser CurrentUser =>
            new CurrentUser(
                int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!),
                User.FindFirstValue(ClaimTypes.Role)!);
    }
}
