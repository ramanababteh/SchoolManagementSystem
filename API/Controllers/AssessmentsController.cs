using Core.Common.Pagination;
using Core.DTOs.Assessments;
using Core.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AssessmentsController : ControllerBase
    {
        private readonly IAssessmentService _assessmentService;

        public AssessmentsController(IAssessmentService assessmentService)
        {
            _assessmentService = assessmentService;
        }

        [HttpPost]
        public async Task<ActionResult<AssessmentDto>> Create(CreateAssessmentDto dto, CancellationToken cancellationToken)
        {
            AssessmentDto assessment = await _assessmentService.CreateAsync(dto, cancellationToken);

            return CreatedAtAction(nameof(GetById), new { id = assessment.Id }, assessment);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<AssessmentDto>> GetById(int id, CancellationToken cancellationToken)
        {
            AssessmentDto assessment = await _assessmentService.GetByIdAsync(id, cancellationToken);

            return Ok(assessment);
        }

        [HttpGet]
        public async Task<ActionResult<PagedResult<AssessmentDto>>> GetPaged([FromQuery] AssessmentQueryParameters parameters, CancellationToken cancellationToken)
        {
            PagedResult<AssessmentDto> assessments = await _assessmentService.GetPagedAsync(parameters, cancellationToken);

            return Ok(assessments);
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<AssessmentDto>> Update(int id, UpdateAssessmentDto dto, CancellationToken cancellationToken)
        {
            AssessmentDto assessment = await _assessmentService.UpdateAsync(id, dto, cancellationToken);

            return Ok(assessment);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            await _assessmentService.DeleteAsync(id, cancellationToken);

            return NoContent();
        }
    }
}
