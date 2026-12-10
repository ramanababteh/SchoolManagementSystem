using Core.Common.Pagination;
using Core.DTOs.Enrollments;
using Core.Models;

namespace Core.Interfaces.Repositories
{
    public interface IEnrollmentRepository
    {
        void Add(Enrollment enrollment);

        Task<Enrollment?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

        Task<bool> ExistsAsync(int studentId, int sectionId, CancellationToken cancellationToken = default);

        Task<List<ClassSubject>> GetClassSubjectsForResultAsync(int sectionId, int enrollmentId, CancellationToken cancellationToken = default);

        Task<bool> HasAttendanceGradesOrInstallmentsAsync(int enrollmentId, CancellationToken cancellationToken = default);

        void Delete(Enrollment enrollment);

        Task<PagedResult<Enrollment>> GetPagedAsync(EnrollmentQueryParameters parameters, CancellationToken cancellationToken = default);
    }
}
