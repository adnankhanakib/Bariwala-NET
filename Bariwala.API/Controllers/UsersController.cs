using Bariwala.API.Filters;
using Bariwala.BLL.Services;
using Bariwala.Common.Constants;
using Bariwala.Common.DTOs.Users;
using Microsoft.AspNetCore.Mvc;

namespace Bariwala.API.Controllers
{
    // Only admins manage users
    [Route("api/[controller]")]
    [CustomAuthorize(Roles.Admin)]
    public class UsersController : ApiControllerBase
    {
        private readonly UserService _userService;

        public UsersController(UserService userService)
        {
            _userService = userService;
        }

        [HttpGet]
        public ActionResult<List<UserDTO>> GetAll() => Ok(_userService.GetAll());

        [HttpGet("{id}")]
        public ActionResult<UserDTO> GetById(int id) => Ok(_userService.GetById(id));

        [HttpPost]
        public ActionResult<UserDTO> Create([FromBody] UserCreateDTO dto)
        {
            var user = _userService.Create(dto);
            return CreatedAtAction(nameof(GetById), new { id = user.Id }, user);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] UserUpdateDTO dto)
        {
            _userService.Update(id, dto);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            _userService.Delete(id, CurrentUser);
            return NoContent();
        }
    }
}
