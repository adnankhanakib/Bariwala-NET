using Bariwala.API.Filters;
using Bariwala.BLL.Services;
using Bariwala.Common.Constants;
using Bariwala.Common.DTOs.Shared;
using Bariwala.Common.DTOs.WorkOrders;
using Microsoft.AspNetCore.Mvc;

namespace Bariwala.API.Controllers
{
    // Owners and admins schedule the work that fixes a maintenance request
    [Route("api/work-orders")]
    [CustomAuthorize(Roles.Admin, Roles.Owner)]
    public class WorkOrdersController : ApiControllerBase
    {
        private readonly WorkOrderService _workOrderService;

        public WorkOrdersController(WorkOrderService workOrderService)
        {
            _workOrderService = workOrderService;
        }

        [HttpPost("/api/maintenance-requests/{requestId}/work-orders")]
        public ActionResult<WorkOrderDTO> Create(int requestId, [FromBody] WorkOrderCreateDTO dto)
        {
            var workOrder = _workOrderService.Create(requestId, dto, CurrentUser);
            return CreatedAtAction(nameof(GetById), new { id = workOrder.Id }, workOrder);
        }

        // GET api/work-orders?status=scheduled&maintenanceRequestId=1&page=1&limit=10
        [HttpGet]
        public ActionResult<PagedResultDTO<WorkOrderDTO>> GetAll([FromQuery] WorkOrderQueryDTO query) =>
            Ok(_workOrderService.GetAll(query, CurrentUser));

        [HttpGet("{id}")]
        public ActionResult<WorkOrderDTO> GetById(int id) => Ok(_workOrderService.GetById(id, CurrentUser));

        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] WorkOrderUpdateDTO dto)
        {
            _workOrderService.Update(id, dto, CurrentUser);
            return NoContent();
        }

        // scheduled -> in_progress -> completed (or cancelled). Also updates the maintenance request.
        [HttpPatch("{id}/status")]
        public ActionResult<WorkOrderDTO> ChangeStatus(int id, [FromBody] WorkOrderStatusDTO dto) =>
            Ok(_workOrderService.ChangeStatus(id, dto, CurrentUser));

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            _workOrderService.Delete(id, CurrentUser);
            return NoContent();
        }
    }
}
