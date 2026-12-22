using Bariwala.API.Filters;
using Bariwala.BLL.Services;
using Bariwala.Common.Constants;
using Bariwala.Common.DTOs.Maintenance;
using Bariwala.Common.DTOs.Shared;
using Microsoft.AspNetCore.Mvc;

namespace Bariwala.API.Controllers
{
    [Route("api/maintenance-requests")]
    public class MaintenanceRequestsController : ApiControllerBase
    {
        private readonly MaintenanceRequestService _maintenanceService;

        public MaintenanceRequestsController(MaintenanceRequestService maintenanceService)
        {
            _maintenanceService = maintenanceService;
        }

        // Tenant reports a problem
        [CustomAuthorize(Roles.Tenant)]
        [HttpPost]
        public ActionResult<MaintenanceRequestDTO> Create([FromBody] MaintenanceRequestCreateDTO dto)
        {
            var request = _maintenanceService.Create(dto, CurrentUser);
            return CreatedAtAction(nameof(GetById), new { id = request.Id }, request);
        }

        // GET api/maintenance-requests?status=submitted&priority=high&flatId=1&dateFrom=2026-01-01&page=1&limit=10
        [CustomAuthorize(Roles.Admin, Roles.Owner)]
        [HttpGet]
        public ActionResult<PagedResultDTO<MaintenanceRequestDTO>> GetAll([FromQuery] MaintenanceQueryDTO query) =>
            Ok(_maintenanceService.GetAll(query, CurrentUser));

        // Tenant: requests I reported (same filters)
        [CustomAuthorize(Roles.Tenant)]
        [HttpGet("/api/tenants/me/maintenance-requests")]
        public ActionResult<PagedResultDTO<MaintenanceRequestDTO>> GetMine([FromQuery] MaintenanceQueryDTO query) =>
            Ok(_maintenanceService.GetMine(query, CurrentUser));

        [CustomAuthorize]
        [HttpGet("{id}")]
        public ActionResult<MaintenanceRequestDTO> GetById(int id) => Ok(_maintenanceService.GetById(id, CurrentUser));

        [CustomAuthorize]
        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] MaintenanceRequestUpdateDTO dto)
        {
            _maintenanceService.Update(id, dto, CurrentUser);
            return NoContent();
        }

        [CustomAuthorize(Roles.Admin, Roles.Owner)]
        [HttpPatch("{id}/status")]
        public ActionResult<MaintenanceRequestDTO> ChangeStatus(int id, [FromBody] MaintenanceStatusDTO dto) =>
            Ok(_maintenanceService.ChangeStatus(id, dto, CurrentUser));

        [CustomAuthorize]
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            _maintenanceService.Delete(id, CurrentUser);
            return NoContent();
        }
    }
}
