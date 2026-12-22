using Bariwala.BLL.DTOs;
using Bariwala.BLL.Services;
using Bariwala.Guard;
using Microsoft.AspNetCore.Mvc;

namespace Bariwala.Controllers
{
    public class AuthController : BaseController
    {
        private readonly IUserService _userService;
        public AuthController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDto dto)
        {
            var user = await _userService.Register(dto);
            return StatusCode(201, user);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            var user = await _userService.Login(dto);
            HttpContext.Session.Clear();
            HttpContext.Session.SetInt32("UserId", user.Id);
            HttpContext.Session.SetString("Role", user.Role);
            return Ok(new { message = "Login successful", user });
        }

        [HttpPost("logout")]
        [SessionAuthorizer]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return Ok(new { message = "Logout successful" });
        }

        [HttpGet("me")]
        [SessionAuthorizer]
        public async Task<IActionResult> Me()
        {
            return Ok(await _userService.GetUser(UserId));
        }
    }
}
