using Microsoft.AspNetCore.Mvc;
using Payments.Application.UseCases.CreatePayment;
using Payments.Application.UseCases.GetPaymentStatus;

namespace Payments.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PaymentsController : ControllerBase
    {
        private readonly ICreatePaymentHandler _createPaymentHandler;
        private readonly IGetPaymentStatusHandler _getPaymentStatusHandler;

        public PaymentsController(ICreatePaymentHandler createPaymentHandler, IGetPaymentStatusHandler getPaymentStatusHandler)
        {
            _createPaymentHandler = createPaymentHandler;
            _getPaymentStatusHandler = getPaymentStatusHandler;
        }

        [HttpPost]
        public async Task<IActionResult> CreatePayment([FromBody] CreatePaymentCommand command)
        {
            if (command == null)
            {
                return BadRequest("Payment data is required.");
            }

            var payment = await _createPaymentHandler.Handle(command, new CancellationToken());

            return CreatedAtAction(nameof(GetPaymentStatus), new { externalOperationId = payment.ExternalOperationId }, payment);
        }

        [HttpGet("{externalOperationId}")]
        public async Task<IActionResult> GetPaymentStatus(Guid externalOperationId)
        {
            if (externalOperationId == Guid.Empty)
            {
                return BadRequest("A valid external operation ID is required.");
            }

            var query = new GetPaymentStatusQuery(externalOperationId);
            var payment = await _getPaymentStatusHandler.Handle(query, new CancellationToken());

            if (payment == null)
            {
                return NotFound();
            }

            return Ok(payment);
        }
    }
}
