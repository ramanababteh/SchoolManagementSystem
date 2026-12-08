using Core.Common.Pagination;

namespace Core.DTOs.Grades
{
    public class GradeQueryParameters : PaginationParameters
    {
        public int? AssessmentId { get; set; }
        public int? EnrollmentId { get; set; }
    }
}
