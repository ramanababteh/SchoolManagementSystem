using Core.Common.Pagination;

namespace Core.DTOs.ClassSubjects
{
    public class ClassSubjectQueryParameters : PaginationParameters
    {
        public int? SubjectId { get; set; }
        public int? SectionId { get; set; }
        public int? SemesterId { get; set; }
        public int? EmployeeId { get; set; }
    }
}
