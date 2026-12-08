using Core.Common.Pagination;
using Core.Enums;

namespace Core.DTOs.Installments
{
    public class InstallmentQueryParameters : PaginationParameters
    {
        public int? EnrollmentId { get; set; }
        public InstallmentStatus? Status { get; set; }
    }
}
