using Bariwala.BLL.DTOs;
using Bariwala.BLL.Services;
using Bariwala.DAL.Model;
using Bariwala.Guard;
using Microsoft.AspNetCore.Mvc;

namespace Bariwala.Controllers
{
    public class VendorController : BaseController
    {
        private readonly IVendorService _vendorService;
        public VendorController(IVendorService vendorService)
        {
            _vendorService = vendorService;
        }

        // Owners can see vendors so they can pick one for a repair
        [HttpGet]
        [SessionAuthorizer(Roles.Admin, Roles.Owner)]
        public async Task<IActionResult> GetVendors()
        {
            return Ok(await _vendorService.GetVendors());
        }

        [HttpGet("{id}")]
        [SessionAuthorizer(Roles.Admin, Roles.Owner)]
        public async Task<IActionResult> GetVendor(int id)
        {
            return Ok(await _vendorService.GetVendor(id));
        }

        [HttpPost]
        [SessionAuthorizer(Roles.Admin)]
        public async Task<IActionResult> CreateVendor(SaveVendorDto dto)
        {
            var vendor = await _vendorService.CreateVendor(dto);
            return CreatedAtAction(nameof(GetVendor), new { id = vendor.Id }, vendor);
        }

        [HttpPut("{id}")]
        [SessionAuthorizer(Roles.Admin)]
        public async Task<IActionResult> UpdateVendor(int id, SaveVendorDto dto)
        {
            return Ok(await _vendorService.UpdateVendor(id, dto));
        }

        [HttpDelete("{id}")]
        [SessionAuthorizer(Roles.Admin)]
        public async Task<IActionResult> DeleteVendor(int id)
        {
            await _vendorService.DeleteVendor(id);
            return NoContent();
        }
    }
}
