using Bariwala.API.Filters;
using Bariwala.BLL.Services;
using Bariwala.Common.Constants;
using Bariwala.Common.DTOs.ProfileUpdateRequests;
using Microsoft.AspNetCore.Mvc;

namespace Bariwala.API.Controllers
{
    [Route("api/profile-update-requests")]
    public class ProfileUpdateRequestsController : ApiControllerBase
    {
        private readonly ProfileUpdateRequestService _requestService;

        public ProfileUpdateRequestsController(ProfileUpdateRequestService requestService)
        {
            _requestService = requestService;
        }

        [CustomAuthorize(Roles.Tenant)]
        [HttpPost]
        public ActionResult<ProfileUpdateRequestDTO> Create([FromBody] ProfileUpdateRequestCreateDTO dto)
        {
            var request = _requestService.Create(dto, CurrentUser);
            return CreatedAtAction(nameof(GetById), new { id = request.Id }, request);
        }

        // Tenant: own. Owner: from tenants of their flats. Admin: all.
        [CustomAuthorize]
        [HttpGet]
        public ActionResult<List<ProfileUpdateRequestDTO>> GetAll() => Ok(_requestService.GetAll(CurrentUser));

        [CustomAuthorize]
        [HttpGet("{id}")]
        public ActionResult<ProfileUpdateRequestDTO> GetById(int id) => Ok(_requestService.GetById(id, CurrentUser));

        // Tenant edits a pending request
        [CustomAuthorize(Roles.Tenant)]
        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] ProfileUpdateRequestUpdateDTO dto)
        {
            _requestService.Update(id, dto, CurrentUser);
            return NoContent();
        }

        // Tenant cancels a pending request
        [CustomAuthorize(Roles.Tenant)]
        [HttpDelete("{id}")]
        public IActionResult Cancel(int id)
        {
            _requestService.Cancel(id, CurrentUser);
            return NoContent();
        }

        [CustomAuthorize(Roles.Admin, Roles.Owner)]
        [HttpPatch("{id}/approve")]
        public ActionResult<ProfileUpdateRequestDTO> Approve(int id) => Ok(_requestService.Approve(id, CurrentUser));

        [CustomAuthorize(Roles.Admin, Roles.Owner)]
        [HttpPatch("{id}/reject")]
        public ActionResult<ProfileUpdateRequestDTO> Reject(int id, [FromBody] ReviewDTO dto) =>
            Ok(_requestService.Reject(id, dto.Note, CurrentUser));
    }
}
