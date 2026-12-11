using API.Extensions;
using Core.Common.Pagination;
using Core.DTOs.Payments;
using Core.Enums;
using Core.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = nameof(UserRole.Accountant))]

    public class PaymentsController : ControllerBase
    {
        private readonly IPaymentService _paymentService;

        public PaymentsController(IPaymentService paymentService)
        {
            _paymentService = paymentService;
        }

        [HttpPost]
        public async Task<ActionResult<PaymentDto>> Create(CreatePaymentDto dto, CancellationToken cancellationToken)
        {
            int receivedByEmployeeId = User.GetEmployeeId();

            PaymentDto payment = await _paymentService.CreateAsync(dto, receivedByEmployeeId, cancellationToken);

            return CreatedAtAction(nameof(GetById), new { id = payment.Id }, payment);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<PaymentDto>> GetById(int id, CancellationToken cancellationToken)
        {
            PaymentDto payment = await _paymentService.GetByIdAsync(id, cancellationToken);

            return Ok(payment);
        }

        [HttpGet]
        public async Task<ActionResult<PagedResult<PaymentDto>>> GetPaged([FromQuery] PaymentQueryParameters parameters, CancellationToken cancellationToken)
        {
            PagedResult<PaymentDto> payments = await _paymentService.GetPagedAsync(parameters, cancellationToken);

            return Ok(payments);
        }
    }
}
