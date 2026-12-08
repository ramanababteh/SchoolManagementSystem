using Core.Common.Pagination;
using Core.DTOs.AcademicYears;
using Core.Models;

namespace Core.Interfaces.Repositories
{
    public interface IAcademicYearRepository
    {
        void Add(AcademicYear academicYear);

        Task<AcademicYear?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

        Task<bool> ExistsByNameAsync(string name, CancellationToken cancellationToken = default);

        Task<bool> HasSemestersOrSectionsAsync(int academicYearId, CancellationToken cancellationToken = default);

        void Delete(AcademicYear academicYear);

        Task<PagedResult<AcademicYear>> GetPagedAsync(AcademicYearQueryParameters parameters, CancellationToken cancellationToken = default);
    }
}
