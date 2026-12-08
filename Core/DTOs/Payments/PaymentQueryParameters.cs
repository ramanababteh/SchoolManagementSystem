using Core.Common.Pagination;

namespace Core.DTOs.Payments
{
    public class PaymentQueryParameters : PaginationParameters
    {
        public int? InstallmentId { get; set; }
    }
}
