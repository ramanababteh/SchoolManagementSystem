using Core.Common.Pagination;
using Core.DTOs.Sections;
using Core.Enums;
using Core.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = nameof(UserRole.Admin))]
    public class SectionsController : ControllerBase
    {
        private readonly ISectionService _sectionService;

        public SectionsController(ISectionService sectionService)
        {
            _sectionService = sectionService;
        }

        [HttpPost]
        public async Task<ActionResult<SectionDto>> Create(CreateSectionDto dto, CancellationToken cancellationToken)
        {
            SectionDto section = await _sectionService.CreateAsync(dto, cancellationToken);

            return CreatedAtAction(nameof(GetById), new { id = section.Id }, section);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<SectionDto>> GetById(int id, CancellationToken cancellationToken)
        {
            SectionDto section = await _sectionService.GetByIdAsync(id, cancellationToken);

            return Ok(section);
        }

        [HttpGet]
        public async Task<ActionResult<PagedResult<SectionDto>>> GetPaged([FromQuery] SectionQueryParameters parameters, CancellationToken cancellationToken)
        {
            PagedResult<SectionDto> sections = await _sectionService.GetPagedAsync(parameters, cancellationToken);

            return Ok(sections);
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<SectionDto>> Update(int id, UpdateSectionDto dto, CancellationToken cancellationToken)
        {
            SectionDto section = await _sectionService.UpdateAsync(id, dto, cancellationToken);

            return Ok(section);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            await _sectionService.DeleteAsync(id, cancellationToken);

            return NoContent();
        }
    }
}
