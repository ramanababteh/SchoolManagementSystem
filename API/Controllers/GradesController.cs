using Core.Common.Pagination;
using Core.DTOs.Grades;
using Core.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GradesController : ControllerBase
    {
        private readonly IGradeService _gradeService;

        public GradesController(IGradeService gradeService)
        {
            _gradeService = gradeService;
        }

        [HttpPost]
        public async Task<ActionResult<GradeDto>> Create(CreateGradeDto dto, [FromQuery] int enteredByEmployeeId, CancellationToken cancellationToken)
        {
            GradeDto grade = await _gradeService.CreateAsync(dto, enteredByEmployeeId, cancellationToken);

            return CreatedAtAction(nameof(GetById), new { id = grade.Id }, grade);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<GradeDto>> GetById(int id, CancellationToken cancellationToken)
        {
            GradeDto grade = await _gradeService.GetByIdAsync(id, cancellationToken);

            return Ok(grade);
        }

        [HttpGet]
        public async Task<ActionResult<PagedResult<GradeDto>>> GetPaged([FromQuery] GradeQueryParameters parameters, CancellationToken cancellationToken)
        {
            PagedResult<GradeDto> grades = await _gradeService.GetPagedAsync(parameters, cancellationToken);

            return Ok(grades);
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<GradeDto>> Update(int id, UpdateGradeDto dto, [FromQuery] int enteredByEmployeeId, CancellationToken cancellationToken)
        {
            GradeDto grade = await _gradeService.UpdateAsync(id, dto, enteredByEmployeeId, cancellationToken);

            return Ok(grade);
        }
    }
}
