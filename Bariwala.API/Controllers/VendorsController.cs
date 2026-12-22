using Bariwala.API.Filters;
using Bariwala.BLL.Services;
using Bariwala.Common.Constants;
using Bariwala.Common.DTOs.Vendors;
using Microsoft.AspNetCore.Mvc;

namespace Bariwala.API.Controllers
{
    [Route("api/[controller]")]
    [CustomAuthorize(Roles.Admin, Roles.Owner)]
    public class VendorsController : ApiControllerBase
    {
        private readonly VendorService _vendorService;

        public VendorsController(VendorService vendorService)
        {
            _vendorService = vendorService;
        }

        // GET api/vendors?activeOnly=true
        [HttpGet]
        public ActionResult<List<VendorDTO>> GetAll([FromQuery] bool activeOnly = false) =>
            Ok(_vendorService.GetAll(activeOnly));

        [HttpGet("{id}")]
        public ActionResult<VendorDTO> GetById(int id) => Ok(_vendorService.GetById(id));

        [HttpPost]
        public ActionResult<VendorDTO> Create([FromBody] VendorCreateDTO dto)
        {
            var vendor = _vendorService.Create(dto);
            return CreatedAtAction(nameof(GetById), new { id = vendor.Id }, vendor);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] VendorUpdateDTO dto)
        {
            _vendorService.Update(id, dto);
            return NoContent();
        }

        // Soft delete: the vendor becomes inactive
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            _vendorService.Deactivate(id);
            return NoContent();
        }
    }
}
