using Bariwala.BLL.DTOs;
using Bariwala.BLL.Services;
using Bariwala.DAL.Model;
using Bariwala.Guard;
using Microsoft.AspNetCore.Mvc;

namespace Bariwala.Controllers
{
    public class MaintenanceController : BaseController
    {
        private readonly IMaintenanceService _maintenanceService;
        public MaintenanceController(IMaintenanceService maintenanceService)
        {
            _maintenanceService = maintenanceService;
        }

        [HttpGet]
        [SessionAuthorizer]
        public async Task<IActionResult> GetRequests()
        {
            return Ok(await _maintenanceService.GetRequests(UserId, Role));
        }

        [HttpGet("{id}")]
        [SessionAuthorizer]
        public async Task<IActionResult> GetRequest(int id)
        {
            return Ok(await _maintenanceService.GetRequest(id, UserId, Role));
        }

        [HttpPost]
        [SessionAuthorizer(Roles.Tenant)]
        public async Task<IActionResult> CreateRequest(SaveMaintenanceDto dto)
        {
            var request = await _maintenanceService.CreateRequest(dto, UserId);
            return CreatedAtAction(nameof(GetRequest), new { id = request.Id }, request);
        }

        [HttpPut("{id}")]
        [SessionAuthorizer(Roles.Tenant)]
        public async Task<IActionResult> UpdateRequest(int id, SaveMaintenanceDto dto)
        {
            return Ok(await _maintenanceService.UpdateRequest(id, dto, UserId));
        }

        [HttpDelete("{id}")]
        [SessionAuthorizer(Roles.Tenant)]
        public async Task<IActionResult> DeleteRequest(int id)
        {
            await _maintenanceService.DeleteRequest(id, UserId);
            return NoContent();
        }

        // The owner changes the status and can choose a vendor for the work
        [HttpPatch("{id}/status")]
        [SessionAuthorizer(Roles.Owner)]
        public async Task<IActionResult> ChangeStatus(int id, ChangeStatusDto dto)
        {
            return Ok(await _maintenanceService.ChangeStatus(id, dto, UserId));
        }
    }
}
