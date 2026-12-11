using Core.Common.Pagination;
using Core.DTOs.Guardians;
using Core.Enums;
using Core.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = nameof(UserRole.Admin))]
    public class GuardiansController : ControllerBase
    {
        private readonly IGuardianService _guardianService;

        public GuardiansController(IGuardianService guardianService)
        {
            _guardianService = guardianService;
        }

        [HttpPost]
        public async Task<ActionResult<GuardianDto>> Create(CreateGuardianDto dto, CancellationToken cancellationToken)
        {
            GuardianDto guardian = await _guardianService.CreateAsync(dto, cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id = guardian.Id }, guardian);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<GuardianDto>> GetById(int id, CancellationToken cancellationToken)
        {
            GuardianDto guardian = await _guardianService.GetByIdAsync(id, cancellationToken);
            return Ok(guardian);
        }

        [HttpGet]
        public async Task<ActionResult<PagedResult<GuardianDto>>> GetPaged([FromQuery] PaginationParameters parameters, CancellationToken cancellationToken)
        {
            PagedResult<GuardianDto> result = await _guardianService.GetPagedAsync(parameters, cancellationToken);
            return Ok(result);
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<GuardianDto>> Update(int id, UpdateGuardianDto dto, CancellationToken cancellationToken)
        {
            GuardianDto guardian = await _guardianService.UpdateAsync(id, dto, cancellationToken);
            return Ok(guardian);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            await _guardianService.DeleteAsync(id, cancellationToken);
            return NoContent();
        }
    }
}
