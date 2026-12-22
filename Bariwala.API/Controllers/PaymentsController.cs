using Bariwala.API.Filters;
using Bariwala.BLL.Services;
using Bariwala.Common.Constants;
using Bariwala.Common.DTOs.Payments;
using Microsoft.AspNetCore.Mvc;

namespace Bariwala.API.Controllers
{
    [Route("api/[controller]")]
    public class PaymentsController : ApiControllerBase
    {
        private readonly PaymentService _paymentService;

        public PaymentsController(PaymentService paymentService)
        {
            _paymentService = paymentService;
        }

        [CustomAuthorize(Roles.Admin, Roles.Owner)]
        [HttpGet]
        public ActionResult<List<PaymentDTO>> GetAll() => Ok(_paymentService.GetAll(CurrentUser));

        [CustomAuthorize(Roles.Admin, Roles.Owner)]
        [HttpGet("{id}")]
        public ActionResult<PaymentDTO> GetById(int id) => Ok(_paymentService.GetById(id, CurrentUser));

        // Record a payment by hand (cash, partial, ...)
        [CustomAuthorize(Roles.Admin, Roles.Owner)]
        [HttpPost]
        public ActionResult<PaymentDTO> Create([FromBody] PaymentCreateDTO dto)
        {
            var payment = _paymentService.Create(dto, CurrentUser);
            return CreatedAtAction(nameof(GetById), new { id = payment.Id }, payment);
        }

        // Pay a whole bill. The tenant of the flat can do this too.
        [CustomAuthorize]
        [HttpPost("pay/{billId}")]
        public ActionResult<PaymentDTO> PayBill(int billId) => Ok(_paymentService.PayBill(billId, CurrentUser));

        [CustomAuthorize(Roles.Admin, Roles.Owner)]
        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] PaymentUpdateDTO dto)
        {
            _paymentService.Update(id, dto, CurrentUser);
            return NoContent();
        }

        [CustomAuthorize(Roles.Admin, Roles.Owner)]
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            _paymentService.Delete(id, CurrentUser);
            return NoContent();
        }
    }
}
