using Core.Common;
using Core.Enums;

namespace Core.DTOs.AcademicYears
{
    public class AcademicYearQueryParameters : PaginationParameters
    {
        public AcademicPeriodStatus? Status { get; set; }
    }
}
