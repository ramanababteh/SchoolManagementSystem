using Core.Common.Pagination;
using Core.Enums;

namespace Core.DTOs.Enrollments
{
    public class EnrollmentQueryParameters : PaginationParameters
    {
        public int? StudentId { get; set; }
        public int? SectionId { get; set; }
        public int? AcademicYearId { get; set; }
        public EnrollmentStatus? Status { get; set; }
    }
}
