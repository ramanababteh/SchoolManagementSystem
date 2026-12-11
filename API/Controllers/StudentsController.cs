using Core.Common.Pagination;
using Core.DTOs.Students;
using Core.Enums;
using Core.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = nameof(UserRole.Admin))]
    public class StudentsController : ControllerBase
    {
        private readonly IStudentService _studentService;

        public StudentsController(IStudentService studentService)
        {
            _studentService = studentService;
        }

        [HttpPost]
        public async Task<ActionResult<StudentDto>> Create(CreateStudentDto dto, CancellationToken cancellationToken)
        {
            StudentDto student = await _studentService.CreateAsync(dto, cancellationToken);

            return CreatedAtAction(nameof(GetById), new { id = student.Id }, student);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<StudentDto>> GetById(int id, CancellationToken cancellationToken)
        {
            StudentDto student = await _studentService.GetByIdAsync(id, cancellationToken);

            return Ok(student);
        }

        [HttpGet]
        public async Task<ActionResult<PagedResult<StudentDto>>> GetPaged([FromQuery] StudentQueryParameters parameters, CancellationToken cancellationToken)
        {
            PagedResult<StudentDto> result = await _studentService.GetPagedAsync(parameters, cancellationToken);

            return Ok(result);
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<StudentDto>> Update(int id, UpdateStudentDto dto, CancellationToken cancellationToken)
        {
            StudentDto student = await _studentService.UpdateAsync(id, dto, cancellationToken);

            return Ok(student);
        }

        [HttpPatch("{id:int}/status")]
        public async Task<IActionResult> UpdateStatus(int id, UpdateStudentStatusDto dto, CancellationToken cancellationToken)
        {
            await _studentService.UpdateStatusAsync(id, dto, cancellationToken);

            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            await _studentService.DeleteAsync(id, cancellationToken);

            return NoContent();
        }
    }
}
