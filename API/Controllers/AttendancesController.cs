using API.Extensions;
using Core.Common.Pagination;
using Core.DTOs.Attendance;
using Core.Enums;
using Core.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class AttendancesController : ControllerBase
    {
        private readonly IAttendanceService _attendanceService;

        public AttendancesController(IAttendanceService attendanceService)
        {
            _attendanceService = attendanceService;
        }

        [HttpPost]
        [Authorize(Roles = nameof(UserRole.Teacher))]
        public async Task<ActionResult<AttendanceDto>> Create(CreateAttendanceDto dto, CancellationToken cancellationToken)
        {
            int recordedByEmployeeId = User.GetEmployeeId();

            AttendanceDto attendance = await _attendanceService.CreateAsync(dto, recordedByEmployeeId, cancellationToken);

            return CreatedAtAction(nameof(GetById), new { id = attendance.Id }, attendance);
        }

        [HttpGet("{id:int}")]
        [Authorize(Roles = nameof(UserRole.Admin) + "," + nameof(UserRole.Teacher))]
        public async Task<ActionResult<AttendanceDto>> GetById(int id, CancellationToken cancellationToken)
        {
            AttendanceDto attendance = await _attendanceService.GetByIdAsync(id, cancellationToken);

            return Ok(attendance);
        }

        [HttpGet]
        [Authorize(Roles = nameof(UserRole.Admin) + "," + nameof(UserRole.Teacher))]
        public async Task<ActionResult<PagedResult<AttendanceDto>>> GetPaged([FromQuery] AttendanceQueryParameters parameters, CancellationToken cancellationToken)
        {
            PagedResult<AttendanceDto> attendances = await _attendanceService.GetPagedAsync(parameters, cancellationToken);

            return Ok(attendances);
        }
    }
}
