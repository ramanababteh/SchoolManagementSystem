using Core.Common.Pagination;
using Core.DTOs.Sections;

namespace Core.Interfaces.Services
{
    public interface ISectionService
    {
        Task<SectionDto> CreateAsync(CreateSectionDto dto, CancellationToken cancellationToken = default);
        Task<SectionDto> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<PagedResult<SectionDto>> GetPagedAsync(SectionQueryParameters parameters, CancellationToken cancellationToken = default);
        Task<SectionDto> UpdateAsync(int id, UpdateSectionDto dto, CancellationToken cancellationToken = default);
        Task DeleteAsync(int id, CancellationToken cancellationToken = default);
    }
}
