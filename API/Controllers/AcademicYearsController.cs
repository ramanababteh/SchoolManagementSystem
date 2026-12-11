using Core.Common.Pagination;
using Core.DTOs.AcademicYears;
using Core.Enums;
using Core.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = nameof(UserRole.Admin))]
    public class AcademicYearsController : ControllerBase
    {
        private readonly IAcademicYearService _academicYearService;

        public AcademicYearsController(IAcademicYearService academicYearService)
        {
            _academicYearService = academicYearService;
        }

        [HttpPost]
        public async Task<ActionResult<AcademicYearDto>> Create(CreateAcademicYearDto dto, CancellationToken cancellationToken)
        {
            AcademicYearDto academicYear = await _academicYearService.CreateAsync(dto, cancellationToken);

            return CreatedAtAction(nameof(GetById), new { id = academicYear.Id }, academicYear);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<AcademicYearDto>> GetById(int id, CancellationToken cancellationToken)
        {
            AcademicYearDto academicYear = await _academicYearService.GetByIdAsync(id, cancellationToken);

            return Ok(academicYear);
        }

        [HttpGet]
        public async Task<ActionResult<PagedResult<AcademicYearDto>>> GetPaged([FromQuery] AcademicYearQueryParameters parameters, CancellationToken cancellationToken)
        {
            PagedResult<AcademicYearDto> result = await _academicYearService.GetPagedAsync(parameters, cancellationToken);

            return Ok(result);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            await _academicYearService.DeleteAsync(id, cancellationToken);

            return NoContent();
        }
    }
}
