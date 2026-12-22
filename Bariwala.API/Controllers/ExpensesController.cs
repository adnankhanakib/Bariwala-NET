using Bariwala.API.Filters;
using Bariwala.BLL.Services;
using Bariwala.Common.Constants;
using Bariwala.Common.DTOs.Expenses;
using Microsoft.AspNetCore.Mvc;

namespace Bariwala.API.Controllers
{
    [Route("api/[controller]")]
    [CustomAuthorize(Roles.Admin, Roles.Owner)]
    public class ExpensesController : ApiControllerBase
    {
        private readonly ExpenseService _expenseService;

        public ExpensesController(ExpenseService expenseService)
        {
            _expenseService = expenseService;
        }

        [HttpGet]
        public ActionResult<List<ExpenseDTO>> GetAll() => Ok(_expenseService.GetAll(CurrentUser));

        [HttpGet("{id}")]
        public ActionResult<ExpenseDTO> GetById(int id) => Ok(_expenseService.GetById(id, CurrentUser));

        [HttpPost]
        public ActionResult<ExpenseDTO> Create([FromBody] ExpenseCreateDTO dto)
        {
            var expense = _expenseService.Create(dto, CurrentUser);
            return CreatedAtAction(nameof(GetById), new { id = expense.Id }, expense);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] ExpenseUpdateDTO dto)
        {
            _expenseService.Update(id, dto, CurrentUser);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            _expenseService.Delete(id, CurrentUser);
            return NoContent();
        }
    }
}
