using Core.Common.Pagination;
using Core.DTOs.Assessments;
using Core.Enums;
using Core.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class AssessmentsController : ControllerBase
    {
        private readonly IAssessmentService _assessmentService;

        public AssessmentsController(IAssessmentService assessmentService)
        {
            _assessmentService = assessmentService;
        }

        [HttpPost]
        [Authorize(Roles = nameof(UserRole.Teacher))]
        public async Task<ActionResult<AssessmentDto>> Create(CreateAssessmentDto dto, CancellationToken cancellationToken)
        {
            AssessmentDto assessment = await _assessmentService.CreateAsync(dto, cancellationToken);

            return CreatedAtAction(nameof(GetById), new { id = assessment.Id }, assessment);
        }

        [HttpGet("{id:int}")]
        [Authorize(Roles = nameof(UserRole.Admin) + "," + nameof(UserRole.Teacher))]
        public async Task<ActionResult<AssessmentDto>> GetById(int id, CancellationToken cancellationToken)
        {
            AssessmentDto assessment = await _assessmentService.GetByIdAsync(id, cancellationToken);

            return Ok(assessment);
        }

        [HttpGet]
        [Authorize(Roles = nameof(UserRole.Admin) + "," + nameof(UserRole.Teacher))]
        public async Task<ActionResult<PagedResult<AssessmentDto>>> GetPaged([FromQuery] AssessmentQueryParameters parameters, CancellationToken cancellationToken)
        {
            PagedResult<AssessmentDto> assessments = await _assessmentService.GetPagedAsync(parameters, cancellationToken);

            return Ok(assessments);
        }

        [HttpPut("{id:int}")]
        [Authorize(Roles = nameof(UserRole.Teacher))]
        public async Task<ActionResult<AssessmentDto>> Update(int id, UpdateAssessmentDto dto, CancellationToken cancellationToken)
        {
            AssessmentDto assessment = await _assessmentService.UpdateAsync(id, dto, cancellationToken);

            return Ok(assessment);
        }

        [HttpDelete("{id:int}")]
        [Authorize(Roles = nameof(UserRole.Teacher))]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            await _assessmentService.DeleteAsync(id, cancellationToken);

            return NoContent();
        }
    }
}
