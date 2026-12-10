using Core.Common.Pagination;
using Core.DTOs.Semesters;

namespace Core.Interfaces.Services
{
    public interface ISemesterService
    {
        Task<SemesterDto> CreateAsync(CreateSemesterDto dto, CancellationToken cancellationToken = default);

        Task<SemesterDto> GetByIdAsync(int id, CancellationToken cancellationToken = default);

        Task<PagedResult<SemesterDto>> GetPagedAsync(SemesterQueryParameters parameters, CancellationToken cancellationToken = default);

        Task UpdateStatusAsync(int id, UpdateSemesterStatusDto dto, CancellationToken cancellationToken = default);

        Task DeleteAsync(int id, CancellationToken cancellationToken = default);
    }
}
