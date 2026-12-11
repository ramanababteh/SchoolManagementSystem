using Core.Common.Pagination;
using Core.DTOs.Semesters;
using Core.Enums;
using Core.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = nameof(UserRole.Admin))]
    public class SemestersController : ControllerBase
    {
        private readonly ISemesterService _semesterService;

        public SemestersController(ISemesterService semesterService)
        {
            _semesterService = semesterService;
        }

        [HttpPost]
        public async Task<ActionResult<SemesterDto>> Create(CreateSemesterDto dto, CancellationToken cancellationToken)
        {
            SemesterDto semester = await _semesterService.CreateAsync(dto, cancellationToken);

            return CreatedAtAction(nameof(GetById), new { id = semester.Id }, semester);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<SemesterDto>> GetById(int id, CancellationToken cancellationToken)
        {
            SemesterDto semester = await _semesterService.GetByIdAsync(id, cancellationToken);

            return Ok(semester);
        }

        [HttpGet]
        public async Task<ActionResult<PagedResult<SemesterDto>>> GetPaged([FromQuery] SemesterQueryParameters parameters, CancellationToken cancellationToken)
        {
            PagedResult<SemesterDto> result = await _semesterService.GetPagedAsync(parameters, cancellationToken);

            return Ok(result);
        }

        [HttpPatch("{id:int}/status")]
        public async Task<IActionResult> UpdateStatus(int id, UpdateSemesterStatusDto dto, CancellationToken cancellationToken)
        {
            await _semesterService.UpdateStatusAsync(id, dto, cancellationToken);

            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            await _semesterService.DeleteAsync(id, cancellationToken);

            return NoContent();
        }
    }
}
