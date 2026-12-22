using Bariwala.BLL.DTOs;
using Bariwala.BLL.Services;
using Bariwala.DAL.Model;
using Bariwala.Guard;
using Microsoft.AspNetCore.Mvc;

namespace Bariwala.Controllers
{
    public class FlatController : BaseController
    {
        private readonly IFlatService _flatService;
        public FlatController(IFlatService flatService)
        {
            _flatService = flatService;
        }

        // Admin: all flats, Owner: own flats, Tenant: the flat he rents
        [HttpGet]
        [SessionAuthorizer]
        public async Task<IActionResult> GetFlats()
        {
            return Ok(await _flatService.GetFlats(UserId, Role));
        }

        [HttpGet("{id}")]
        [SessionAuthorizer]
        public async Task<IActionResult> GetFlat(int id)
        {
            return Ok(await _flatService.GetFlat(id, UserId, Role));
        }

        [HttpPost]
        [SessionAuthorizer(Roles.Owner)]
        public async Task<IActionResult> CreateFlat(SaveFlatDto dto)
        {
            var flat = await _flatService.CreateFlat(dto, UserId);
            return CreatedAtAction(nameof(GetFlat), new { id = flat.Id }, flat);
        }

        [HttpPut("{id}")]
        [SessionAuthorizer(Roles.Owner)]
        public async Task<IActionResult> UpdateFlat(int id, SaveFlatDto dto)
        {
            return Ok(await _flatService.UpdateFlat(id, dto, UserId));
        }

        [HttpDelete("{id}")]
        [SessionAuthorizer(Roles.Owner)]
        public async Task<IActionResult> DeleteFlat(int id)
        {
            await _flatService.DeleteFlat(id, UserId);
            return NoContent();
        }

        [HttpPatch("{id}/assign-tenant")]
        [SessionAuthorizer(Roles.Owner)]
        public async Task<IActionResult> AssignTenant(int id, AssignTenantDto dto)
        {
            return Ok(await _flatService.AssignTenant(id, dto, UserId));
        }

        [HttpPatch("{id}/remove-tenant")]
        [SessionAuthorizer(Roles.Owner)]
        public async Task<IActionResult> RemoveTenant(int id)
        {
            return Ok(await _flatService.RemoveTenant(id, UserId));
        }
    }
}
