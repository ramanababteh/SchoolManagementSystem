using API.Extensions;
using Core.Common.Pagination;
using Core.DTOs.Grades;
using Core.Enums;
using Core.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class GradesController : ControllerBase
    {
        private readonly IGradeService _gradeService;

        public GradesController(IGradeService gradeService)
        {
            _gradeService = gradeService;
        }

        [HttpPost]
        [Authorize(Roles = nameof(UserRole.Teacher))]
        public async Task<ActionResult<GradeDto>> Create(CreateGradeDto dto, CancellationToken cancellationToken)
        {
            int enteredByEmployeeId = User.GetEmployeeId();

            GradeDto grade = await _gradeService.CreateAsync(dto, enteredByEmployeeId, cancellationToken);

            return CreatedAtAction(nameof(GetById), new { id = grade.Id }, grade);
        }

        [HttpGet("{id:int}")]
        [Authorize(Roles = nameof(UserRole.Admin) + "," + nameof(UserRole.Teacher))]
        public async Task<ActionResult<GradeDto>> GetById(int id, CancellationToken cancellationToken)
        {
            GradeDto grade = await _gradeService.GetByIdAsync(id, cancellationToken);

            return Ok(grade);
        }

        [HttpGet]
        [Authorize(Roles = nameof(UserRole.Admin) + "," + nameof(UserRole.Teacher))]
        public async Task<ActionResult<PagedResult<GradeDto>>> GetPaged([FromQuery] GradeQueryParameters parameters, CancellationToken cancellationToken)
        {
            PagedResult<GradeDto> grades = await _gradeService.GetPagedAsync(parameters, cancellationToken);

            return Ok(grades);
        }

        [HttpPut("{id:int}")]
        [Authorize(Roles = nameof(UserRole.Teacher))]
        public async Task<ActionResult<GradeDto>> Update(int id, UpdateGradeDto dto, CancellationToken cancellationToken)
        {
            int enteredByEmployeeId = User.GetEmployeeId();

            GradeDto grade = await _gradeService.UpdateAsync(id, dto, enteredByEmployeeId, cancellationToken);

            return Ok(grade);
        }
    }
}
