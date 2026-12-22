using Bariwala.BLL.DTOs;
using Bariwala.BLL.Services;
using Bariwala.DAL.Model;
using Bariwala.Guard;
using Microsoft.AspNetCore.Mvc;

namespace Bariwala.Controllers
{
    public class BillController : BaseController
    {
        private readonly IBillService _billService;
        public BillController(IBillService billService)
        {
            _billService = billService;
        }

        // Admin: all bills, Owner: bills of own flats, Tenant: own bills
        [HttpGet]
        [SessionAuthorizer]
        public async Task<IActionResult> GetBills()
        {
            return Ok(await _billService.GetBills(UserId, Role));
        }

        [HttpGet("{id}")]
        [SessionAuthorizer]
        public async Task<IActionResult> GetBill(int id)
        {
            return Ok(await _billService.GetBill(id, UserId, Role));
        }

        [HttpPost]
        [SessionAuthorizer(Roles.Owner)]
        public async Task<IActionResult> CreateBill(CreateBillDto dto)
        {
            var bill = await _billService.CreateBill(dto, UserId);
            return CreatedAtAction(nameof(GetBill), new { id = bill.Id }, bill);
        }

        [HttpPut("{id}")]
        [SessionAuthorizer(Roles.Owner)]
        public async Task<IActionResult> UpdateBill(int id, UpdateBillDto dto)
        {
            return Ok(await _billService.UpdateBill(id, dto, UserId));
        }

        [HttpDelete("{id}")]
        [SessionAuthorizer(Roles.Owner)]
        public async Task<IActionResult> DeleteBill(int id)
        {
            await _billService.DeleteBill(id, UserId);
            return NoContent();
        }
    }
}
