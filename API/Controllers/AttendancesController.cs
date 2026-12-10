using Core.Common.Pagination;
using Core.DTOs.Attendance;
using Core.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AttendancesController : ControllerBase
    {
        private readonly IAttendanceService _attendanceService;

        public AttendancesController(IAttendanceService attendanceService)
        {
            _attendanceService = attendanceService;
        }

        [HttpPost]
        public async Task<ActionResult<AttendanceDto>> Create(CreateAttendanceDto dto, [FromQuery, Range(1, int.MaxValue)] int recordedByEmployeeId, CancellationToken cancellationToken)
        {
            AttendanceDto attendance = await _attendanceService.CreateAsync(dto, recordedByEmployeeId, cancellationToken);

            return CreatedAtAction(nameof(GetById), new { id = attendance.Id }, attendance);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<AttendanceDto>> GetById(int id, CancellationToken cancellationToken)
        {
            AttendanceDto attendance = await _attendanceService.GetByIdAsync(id, cancellationToken);

            return Ok(attendance);
        }

        [HttpGet]
        public async Task<ActionResult<PagedResult<AttendanceDto>>> GetPaged([FromQuery] AttendanceQueryParameters parameters, CancellationToken cancellationToken)
        {
            PagedResult<AttendanceDto> attendances = await _attendanceService.GetPagedAsync(parameters, cancellationToken);

            return Ok(attendances);
        }
    }
}
