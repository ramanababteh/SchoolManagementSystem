using API.Extensions;
using Core.Common.Pagination;
using Core.DTOs.Enrollments;
using Core.Enums;
using Core.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = nameof(UserRole.Admin))]
    public class EnrollmentsController : ControllerBase
    {
        private readonly IEnrollmentService _enrollmentService;

        public EnrollmentsController(IEnrollmentService enrollmentService)
        {
            _enrollmentService = enrollmentService;
        }

        [HttpPost]
        public async Task<ActionResult<EnrollmentDto>> Create(CreateEnrollmentDto dto, CancellationToken cancellationToken)
        {
            EnrollmentDto enrollment = await _enrollmentService.CreateAsync(dto, cancellationToken);

            return CreatedAtAction(nameof(GetById), new { id = enrollment.Id }, enrollment);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<EnrollmentDto>> GetById(int id, CancellationToken cancellationToken)
        {
            EnrollmentDto enrollment = await _enrollmentService.GetByIdAsync(id, cancellationToken);

            return Ok(enrollment);
        }

        [HttpGet]
        public async Task<ActionResult<PagedResult<EnrollmentDto>>> GetPaged([FromQuery] EnrollmentQueryParameters parameters, CancellationToken cancellationToken)
        {
            PagedResult<EnrollmentDto> enrollments = await _enrollmentService.GetPagedAsync(parameters, cancellationToken);

            return Ok(enrollments);
        }

        [HttpPost("{id:int}/calculate-final-result")]
        public async Task<ActionResult<EnrollmentDto>> CalculateFinalResult(int id, CancellationToken cancellationToken)
        {
            EnrollmentDto enrollment = await _enrollmentService.CalculateFinalResultAsync(id, cancellationToken);

            return Ok(enrollment);
        }

        [HttpPatch("{id:int}/approve-final-result")]
        public async Task<ActionResult<EnrollmentDto>> ApproveFinalResult(int id, CancellationToken cancellationToken)
        {
            int approvedByEmployeeId = User.GetEmployeeId();

            EnrollmentDto enrollment = await _enrollmentService.ApproveFinalResultAsync(id, approvedByEmployeeId, cancellationToken);

            return Ok(enrollment);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            await _enrollmentService.DeleteAsync(id, cancellationToken);

            return NoContent();
        }
    }
}
