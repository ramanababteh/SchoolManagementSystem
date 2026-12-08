using Core.Common.Pagination;
using Core.Enums;

namespace Core.DTOs.Semesters
{
    public class SemesterQueryParameters : PaginationParameters
    {
        public int? AcademicYearId { get; set; }

        public AcademicPeriodStatus? Status { get; set; }
    }
}
