using Core.Common.Pagination;
using Core.DTOs.Installments;
using Core.Models;

namespace Core.Interfaces.Repositories
{
    public interface IInstallmentRepository
    {
        void Add(Installment installment);

        Task<Installment?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

        Task<bool> ExistsAsync(int enrollmentId, int installmentNumber, CancellationToken cancellationToken = default);

        Task<bool> HasPaymentsAsync(int installmentId, CancellationToken cancellationToken = default);

        void Delete(Installment installment);

        Task<PagedResult<Installment>> GetPagedAsync(InstallmentQueryParameters parameters, CancellationToken cancellationToken = default);
    }
}
