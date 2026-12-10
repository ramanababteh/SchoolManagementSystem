using Core.Common.Pagination;
using Core.DTOs.Attendance;
using Core.Models;

namespace Core.Interfaces.Repositories
{
    public interface IAttendanceRepository
    {
        void Add(Attendance attendance);

        Task<Attendance?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

        Task<bool> ExistsAsync(int enrollmentId, DateOnly attendanceDate, CancellationToken cancellationToken = default);

        Task<PagedResult<Attendance>> GetPagedAsync(AttendanceQueryParameters parameters, CancellationToken cancellationToken = default);
    }
}
