using Core.Common;
using Core.Enums;

namespace Core.DTOs.Payments
{
    public class PaymentQueryParameters : PaginationParameters
    {
        public int? InstallmentId { get; set; }
    }
}
