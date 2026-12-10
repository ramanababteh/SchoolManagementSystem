using Core.Common.Pagination;
using Core.DTOs.Guardians;

namespace Core.Interfaces.Services
{
    public interface IGuardianService
    {
        Task<GuardianDto> CreateAsync(CreateGuardianDto dto, CancellationToken cancellationToken = default);

        Task<GuardianDto> GetByIdAsync(int id, CancellationToken cancellationToken = default);

        Task<PagedResult<GuardianDto>> GetPagedAsync(PaginationParameters parameters, CancellationToken cancellationToken = default);

        Task<GuardianDto> UpdateAsync(int id, UpdateGuardianDto dto, CancellationToken cancellationToken = default);

        Task DeleteAsync(int id, CancellationToken cancellationToken = default);
    }
}
