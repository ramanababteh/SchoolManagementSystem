using Core.Common.Pagination;
using Core.DTOs.Installments;
using Core.Enums;
using Core.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = nameof(UserRole.Accountant))]
    public class InstallmentsController : ControllerBase
    {
        private readonly IInstallmentService _installmentService;

        public InstallmentsController(IInstallmentService installmentService)
        {
            _installmentService = installmentService;
        }

        [HttpPost]
        public async Task<ActionResult<InstallmentDto>> Create(CreateInstallmentDto dto, CancellationToken cancellationToken)
        {
            InstallmentDto installment = await _installmentService.CreateAsync(dto, cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id = installment.Id }, installment);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<InstallmentDto>> GetById(int id, CancellationToken cancellationToken)
        {
            InstallmentDto installment = await _installmentService.GetByIdAsync(id, cancellationToken);
            return Ok(installment);
        }

        [HttpGet]
        public async Task<ActionResult<PagedResult<InstallmentDto>>> GetPaged([FromQuery] InstallmentQueryParameters parameters, CancellationToken cancellationToken)
        {
            PagedResult<InstallmentDto> installments = await _installmentService.GetPagedAsync(parameters, cancellationToken);
            return Ok(installments);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            await _installmentService.DeleteAsync(id, cancellationToken);
            return NoContent();
        }
    }
}
