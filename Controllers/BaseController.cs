using Microsoft.AspNetCore.Mvc;

namespace Bariwala.Controllers
{
    // Gives every controller easy access to the logged in user
    [Route("api/[controller]")]
    [ApiController]
    public abstract class BaseController : ControllerBase
    {
        protected int UserId => HttpContext.Session.GetInt32("UserId")!.Value;
        protected string Role => HttpContext.Session.GetString("Role")!;
    }
}
