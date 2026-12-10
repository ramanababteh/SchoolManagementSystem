using Core.Common.Pagination;
using Core.DTOs.Installments;

namespace Core.Interfaces.Services
{
    public interface IInstallmentService
    {
        Task<InstallmentDto> CreateAsync(CreateInstallmentDto dto, CancellationToken cancellationToken = default);

        Task<InstallmentDto> GetByIdAsync(int id, CancellationToken cancellationToken = default);

        Task<PagedResult<InstallmentDto>> GetPagedAsync(InstallmentQueryParameters parameters, CancellationToken cancellationToken = default);

        Task DeleteAsync(int id, CancellationToken cancellationToken = default);
    }
}
