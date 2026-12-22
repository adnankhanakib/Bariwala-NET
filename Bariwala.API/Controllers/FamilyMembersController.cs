using Bariwala.API.Filters;
using Bariwala.BLL.Services;
using Bariwala.Common.Constants;
using Bariwala.Common.DTOs.FamilyMembers;
using Bariwala.Common.DTOs.ProfileUpdateRequests;
using Microsoft.AspNetCore.Mvc;

namespace Bariwala.API.Controllers
{
    // A tenant's own family list. Add, update and delete do not change the table
    // straight away: each one creates a profile update request for the owner to approve.
    [Route("api/tenants/me/family-members")]
    public class FamilyMembersController : ApiControllerBase
    {
        private readonly FamilyMemberService _familyService;

        public FamilyMembersController(FamilyMemberService familyService)
        {
            _familyService = familyService;
        }

        [CustomAuthorize(Roles.Tenant)]
        [HttpGet]
        public ActionResult<List<FamilyMemberDTO>> GetMine() => Ok(_familyService.GetMine(CurrentUser));

        [CustomAuthorize(Roles.Tenant)]
        [HttpGet("{id}")]
        public ActionResult<FamilyMemberDTO> GetById(int id) => Ok(_familyService.GetMineById(id, CurrentUser));

        [CustomAuthorize(Roles.Tenant)]
        [HttpPost]
        public ActionResult<ProfileUpdateRequestDTO> RequestAdd([FromBody] FamilyMemberCreateDTO dto) =>
            CreatedRequest(_familyService.RequestAdd(dto, CurrentUser));

        [CustomAuthorize(Roles.Tenant)]
        [HttpPut("{id}")]
        public ActionResult<ProfileUpdateRequestDTO> RequestUpdate(int id, [FromBody] FamilyMemberUpdateDTO dto) =>
            CreatedRequest(_familyService.RequestUpdate(id, dto, CurrentUser));

        [CustomAuthorize(Roles.Tenant)]
        [HttpDelete("{id}")]
        public ActionResult<ProfileUpdateRequestDTO> RequestDelete(int id) =>
            CreatedRequest(_familyService.RequestDelete(id, CurrentUser));

        // Owner or admin: family members of one tenant
        // (the leading "/" replaces the controller's route)
        [CustomAuthorize(Roles.Admin, Roles.Owner)]
        [HttpGet("/api/tenants/{tenantId}/family-members")]
        public ActionResult<List<FamilyMemberDTO>> GetForTenant(int tenantId) =>
            Ok(_familyService.GetForTenant(tenantId, CurrentUser));

        // 201 Created, pointing at the new request in ProfileUpdateRequestsController
        private ActionResult<ProfileUpdateRequestDTO> CreatedRequest(ProfileUpdateRequestDTO request) =>
            CreatedAtAction(nameof(ProfileUpdateRequestsController.GetById), "ProfileUpdateRequests",
                new { id = request.Id }, request);
    }
}
