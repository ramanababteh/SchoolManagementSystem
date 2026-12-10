using Core.Common.Pagination;
using Core.DTOs.Sections;
using Core.Models;

namespace Core.Interfaces.Repositories
{
    public interface ISectionRepository
    {
        void Add(Section section);

        Task<Section?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

        Task<bool> ExistsAsync(int academicYearId, int gradeLevel, string name, int? excludedSectionId = null, CancellationToken cancellationToken = default);

        Task<bool> HasEnrollmentsOrClassSubjectsAsync(int sectionId, CancellationToken cancellationToken = default);

        Task<int> GetActiveEnrollmentCountAsync(int sectionId, CancellationToken cancellationToken = default);

        void Delete(Section section);

        Task<PagedResult<Section>> GetPagedAsync(SectionQueryParameters parameters, CancellationToken cancellationToken = default);
    }
}
