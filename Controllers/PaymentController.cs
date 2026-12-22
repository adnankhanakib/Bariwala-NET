using Bariwala.BLL.DTOs;
using Bariwala.BLL.Services;
using Bariwala.DAL.Model;
using Bariwala.Guard;
using Microsoft.AspNetCore.Mvc;

namespace Bariwala.Controllers
{
    public class PaymentController : BaseController
    {
        private readonly IPaymentService _paymentService;
        public PaymentController(IPaymentService paymentService)
        {
            _paymentService = paymentService;
        }

        [HttpGet]
        [SessionAuthorizer]
        public async Task<IActionResult> GetPayments()
        {
            return Ok(await _paymentService.GetPayments(UserId, Role));
        }

        [HttpGet("{id}")]
        [SessionAuthorizer]
        public async Task<IActionResult> GetPayment(int id)
        {
            return Ok(await _paymentService.GetPayment(id, UserId, Role));
        }

        [HttpPost]
        [SessionAuthorizer(Roles.Tenant)]
        public async Task<IActionResult> PayBill(CreatePaymentDto dto)
        {
            var payment = await _paymentService.PayBill(dto, UserId);
            return CreatedAtAction(nameof(GetPayment), new { id = payment.Id }, payment);
        }
    }
}
