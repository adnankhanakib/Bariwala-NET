using Bariwala.API.Filters;
using Bariwala.BLL.Services;
using Bariwala.Common.Constants;
using Bariwala.Common.DTOs.Flats;
using Microsoft.AspNetCore.Mvc;

namespace Bariwala.API.Controllers
{
    [Route("api/[controller]")]
    public class FlatsController : ApiControllerBase
    {
        private readonly FlatService _flatService;

        public FlatsController(FlatService flatService)
        {
            _flatService = flatService;
        }

        // Admin: all flats. Owner: own flats.
        [CustomAuthorize(Roles.Admin, Roles.Owner)]
        [HttpGet]
        public ActionResult<List<FlatDTO>> GetAll() => Ok(_flatService.GetAll(CurrentUser));

        [CustomAuthorize(Roles.Admin)]
        [HttpGet("owner/{ownerId}")]
        public ActionResult<List<FlatDTO>> GetByOwner(int ownerId) => Ok(_flatService.GetByOwner(ownerId));

        [CustomAuthorize(Roles.Admin, Roles.Owner)]
        [HttpGet("tenants")]
        public ActionResult<List<FlatTenantDTO>> GetTenants() => Ok(_flatService.GetTenants(CurrentUser));

        // Tenant: the flat I rent
        [CustomAuthorize(Roles.Tenant)]
        [HttpGet("my-flat")]
        public ActionResult<FlatDTO> GetMyFlat() => Ok(_flatService.GetMyFlat(CurrentUser));

        [CustomAuthorize(Roles.Admin, Roles.Owner)]
        [HttpGet("{id}")]
        public ActionResult<FlatDTO> GetById(int id) => Ok(_flatService.GetById(id, CurrentUser));

        [CustomAuthorize(Roles.Admin, Roles.Owner)]
        [HttpPost]
        public ActionResult<FlatDTO> Create([FromBody] FlatCreateDTO dto)
        {
            var flat = _flatService.Create(dto, CurrentUser);
            return CreatedAtAction(nameof(GetById), new { id = flat.Id }, flat);
        }

        [CustomAuthorize(Roles.Admin, Roles.Owner)]
        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] FlatUpdateDTO dto)
        {
            _flatService.Update(id, dto, CurrentUser);
            return NoContent();
        }

        [CustomAuthorize(Roles.Admin, Roles.Owner)]
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            _flatService.Delete(id, CurrentUser);
            return NoContent();
        }

        [CustomAuthorize(Roles.Admin, Roles.Owner)]
        [HttpPatch("{id}/assign-tenant")]
        public ActionResult<FlatDTO> AssignTenant(int id, [FromBody] AssignTenantDTO dto) =>
            Ok(_flatService.AssignTenant(id, dto, CurrentUser));

        [CustomAuthorize(Roles.Admin, Roles.Owner)]
        [HttpPatch("{id}/evict-tenant")]
        public ActionResult<FlatDTO> EvictTenant(int id) => Ok(_flatService.EvictTenant(id, CurrentUser));
    }
}
