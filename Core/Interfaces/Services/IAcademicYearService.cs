using Core.Common.Pagination;
using Core.DTOs.AcademicYears;

namespace Core.Interfaces.Services
{
    public interface IAcademicYearService
    {
        Task<AcademicYearDto> CreateAsync(CreateAcademicYearDto dto, CancellationToken cancellationToken = default);

        Task<AcademicYearDto> GetByIdAsync(int id, CancellationToken cancellationToken = default);

        Task<PagedResult<AcademicYearDto>> GetPagedAsync(AcademicYearQueryParameters parameters, CancellationToken cancellationToken = default);

        Task DeleteAsync(int id, CancellationToken cancellationToken = default);
    }
}
