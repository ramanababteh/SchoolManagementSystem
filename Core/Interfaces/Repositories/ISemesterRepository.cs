using Core.Common.Pagination;
using Core.DTOs.Semesters;
using Core.Models;

namespace Core.Interfaces.Repositories
{
    public interface ISemesterRepository
    {
        void Add(Semester semester);

        Task<Semester?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

        Task<List<Semester>> GetByAcademicYearIdAsync(int academicYearId, CancellationToken cancellationToken = default);

        Task<bool> HasClassSubjectsAsync(int semesterId, CancellationToken cancellationToken = default);

        void Delete(Semester semester);

        Task<PagedResult<Semester>> GetPagedAsync(SemesterQueryParameters parameters, CancellationToken cancellationToken = default);
    }
}
