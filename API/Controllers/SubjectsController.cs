using Core.Common.Pagination;
using Core.DTOs.Subjects;
using Core.Enums;
using Core.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = nameof(UserRole.Admin))]
    public class SubjectsController : ControllerBase
    {
        private readonly ISubjectService _subjectService;

        public SubjectsController(ISubjectService subjectService)
        {
            _subjectService = subjectService;
        }

        [HttpPost]
        public async Task<ActionResult<SubjectDto>> Create(CreateSubjectDto dto, CancellationToken cancellationToken)
        {
            SubjectDto subject = await _subjectService.CreateAsync(dto, cancellationToken);

            return CreatedAtAction(nameof(GetById), new { id = subject.Id }, subject);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<SubjectDto>> GetById(int id, CancellationToken cancellationToken)
        {
            SubjectDto subject = await _subjectService.GetByIdAsync(id, cancellationToken);

            return Ok(subject);
        }

        [HttpGet]
        public async Task<ActionResult<PagedResult<SubjectDto>>> GetPaged([FromQuery] PaginationParameters parameters, CancellationToken cancellationToken)
        {
            PagedResult<SubjectDto> subjects = await _subjectService.GetPagedAsync(parameters, cancellationToken);

            return Ok(subjects);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            await _subjectService.DeleteAsync(id, cancellationToken);

            return NoContent();
        }
    }
}
