using Core.Common.Pagination;
using Core.Enums;

namespace Core.DTOs.Students
{
    public class StudentQueryParameters : PaginationParameters
    {
        public StudentStatus? Status { get; set; }

        public int? GuardianId { get; set; }
    }
}
