using Core.Common.Pagination;
using Core.DTOs.ClassSubjects;
using Core.Enums;
using Core.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = nameof(UserRole.Admin))]
    public class ClassSubjectsController : ControllerBase
    {
        private readonly IClassSubjectService _classSubjectService;

        public ClassSubjectsController(IClassSubjectService classSubjectService)
        {
            _classSubjectService = classSubjectService;
        }

        [HttpPost]
        public async Task<ActionResult<ClassSubjectDto>> Create(CreateClassSubjectDto dto, CancellationToken cancellationToken)
        {
            ClassSubjectDto classSubject = await _classSubjectService.CreateAsync(dto, cancellationToken);

            return CreatedAtAction(nameof(GetById), new { id = classSubject.Id }, classSubject);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<ClassSubjectDto>> GetById(int id, CancellationToken cancellationToken)
        {
            ClassSubjectDto classSubject = await _classSubjectService.GetByIdAsync(id, cancellationToken);

            return Ok(classSubject);
        }

        [HttpGet]
        public async Task<ActionResult<PagedResult<ClassSubjectDto>>> GetPaged([FromQuery] ClassSubjectQueryParameters parameters, CancellationToken cancellationToken)
        {
            PagedResult<ClassSubjectDto> classSubjects = await _classSubjectService.GetPagedAsync(parameters, cancellationToken);

            return Ok(classSubjects);
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<ClassSubjectDto>> Update(int id, UpdateClassSubjectDto dto, CancellationToken cancellationToken)
        {
            ClassSubjectDto classSubject = await _classSubjectService.UpdateAsync(id, dto, cancellationToken);

            return Ok(classSubject);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            await _classSubjectService.DeleteAsync(id, cancellationToken);

            return NoContent();
        }
    }
}
