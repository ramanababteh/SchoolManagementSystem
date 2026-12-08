using Core.Common.Pagination;
using Core.Enums;

namespace Core.DTOs.Assessments
{
    public class AssessmentQueryParameters : PaginationParameters
    {
        public int? ClassSubjectId { get; set; }
        public AssessmentType? Type { get; set; }
    }
}
