using Core.Common.Pagination;
using Core.DTOs.Payments;
using Core.Models;

namespace Core.Interfaces.Repositories
{
    public interface IPaymentRepository
    {
        void Add(Payment payment);

        Task<Payment?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

        Task<decimal> GetTotalPaidAsync(int installmentId, CancellationToken cancellationToken = default);

        Task<PagedResult<Payment>> GetPagedAsync(PaymentQueryParameters parameters, CancellationToken cancellationToken = default);
    }
}
