using Core.Common.Pagination;
using Core.DTOs.Payments;

namespace Core.Interfaces.Services
{
    public interface IPaymentService
    {
        Task<PaymentDto> CreateAsync(CreatePaymentDto dto, int receivedByEmployeeId, CancellationToken cancellationToken = default);
        Task<PaymentDto> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<PagedResult<PaymentDto>> GetPagedAsync(PaymentQueryParameters parameters, CancellationToken cancellationToken = default);
    }
}
