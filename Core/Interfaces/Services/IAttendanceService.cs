using Core.Common.Pagination;
using Core.DTOs.Attendance;

namespace Core.Interfaces.Services
{
    public interface IAttendanceService
    {
        // TODO: Initially, until we add authentication & authorization, employee identity is passed as input.
        Task<AttendanceDto> CreateAsync(CreateAttendanceDto dto, int recordedByEmployeeId, CancellationToken cancellationToken = default);

        Task<AttendanceDto> GetByIdAsync(int id, CancellationToken cancellationToken = default);

        Task<PagedResult<AttendanceDto>> GetPagedAsync(AttendanceQueryParameters parameters, CancellationToken cancellationToken = default);
    }
}
 