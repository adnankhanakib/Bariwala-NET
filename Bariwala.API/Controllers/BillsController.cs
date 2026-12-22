using Bariwala.API.Filters;
using Bariwala.BLL.Services;
using Bariwala.Common.Constants;
using Bariwala.Common.DTOs.Bills;
using Microsoft.AspNetCore.Mvc;

namespace Bariwala.API.Controllers
{
    [Route("api/[controller]")]
    public class BillsController : ApiControllerBase
    {
        private readonly BillService _billService;

        public BillsController(BillService billService)
        {
            _billService = billService;
        }

        [CustomAuthorize(Roles.Admin, Roles.Owner)]
        [HttpGet]
        public ActionResult<List<BillDTO>> GetAll() => Ok(_billService.GetAll(CurrentUser));

        // Tenant: bills for the flat I rent
        [CustomAuthorize(Roles.Tenant)]
        [HttpGet("my-bills")]
        public ActionResult<List<BillDTO>> GetMyBills() => Ok(_billService.GetMyBills(CurrentUser));

        [CustomAuthorize]
        [HttpGet("{id}")]
        public ActionResult<BillDTO> GetById(int id) =>
            Ok(_billService.GetById(id, CurrentUser));

        [CustomAuthorize(Roles.Admin, Roles.Owner)]
        [HttpPost]
        public ActionResult<BillDTO> Create([FromBody] BillCreateDTO dto)
        {
            var bill = _billService.Create(dto, CurrentUser);
            return CreatedAtAction(nameof(GetById), new { id = bill.Id }, bill);
        }

        [CustomAuthorize(Roles.Admin, Roles.Owner)]
        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] BillUpdateDTO dto)
        {
            _billService.Update(id, dto, CurrentUser);
            return NoContent();
        }

        [CustomAuthorize(Roles.Admin, Roles.Owner)]
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            _billService.Delete(id, CurrentUser);
            return NoContent();
        }
    }
}
