using System.Security.Claims;
using Bariwala.API.Auth;
using Bariwala.API.Filters;
using Bariwala.BLL.Services;
using Bariwala.Common.DTOs.Auth;
using Bariwala.Common.DTOs.Users;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;

namespace Bariwala.API.Controllers
{
    [Route("api/auth")]
    public class AuthController : ApiControllerBase
    {
        private readonly AuthService _authService;
        private readonly UserService _userService;

        public AuthController(AuthService authService, UserService userService)
        {
            _authService = authService;
            _userService = userService;
        }

        // POST api/auth/register   (creates a tenant account)
        [HttpPost("register")]
        public ActionResult<UserDTO> Register([FromBody] RegisterDTO dto)
        {
            var user = _authService.Register(dto);
            return Created("/api/auth/me", user);
        }

        // POST api/auth/login
        [HttpPost("login")]
        public async Task<ActionResult<UserDTO>> Login([FromBody] LoginDTO dto)
        {
            // 1. Validate credentials (BLL verifies the password hash)
            var user = _authService.Login(dto);

            // 2. Create claims
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Name),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role)
            };
            var identity = new ClaimsIdentity(claims, AuthConstants.Scheme);
            var principal = new ClaimsPrincipal(identity);

            // 3. Sign in: ASP.NET Core sends the encrypted, HttpOnly login cookie
            await HttpContext.SignInAsync(AuthConstants.Scheme, principal);

            // 4. Keep a few small extras in session (never the password)
            HttpContext.Session.SetInt32(SessionKeys.UserId, user.Id);
            HttpContext.Session.SetString(SessionKeys.UserRole, user.Role);
            HttpContext.Session.SetString(SessionKeys.UserName, user.Name);
            HttpContext.Session.SetString(SessionKeys.LoggedInAt, DateTime.UtcNow.ToString("o"));

            return Ok(user);
        }

        // POST api/auth/logout   (clears the login cookie and the session)
        [HttpPost("logout")]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(AuthConstants.Scheme);
            HttpContext.Session.Clear();
            return NoContent();
        }

        // GET api/auth/me   (who am I, and what is in my session)
        [CustomAuthorize]
        [HttpGet("me")]
        public ActionResult<SessionInfoDTO> Me()
        {
            return Ok(new SessionInfoDTO
            {
                User = _userService.GetById(CurrentUser.Id),
                SessionUserId = HttpContext.Session.GetInt32(SessionKeys.UserId),
                SessionRole = HttpContext.Session.GetString(SessionKeys.UserRole),
                LoggedInAt = HttpContext.Session.GetString(SessionKeys.LoggedInAt)
            });
        }
    }
}
