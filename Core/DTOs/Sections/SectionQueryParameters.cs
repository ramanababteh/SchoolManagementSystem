using Core.Common;

namespace Core.DTOs.Sections
{
    public class SectionQueryParameters : PaginationParameters
    {
        public int? AcademicYearId { get; set; }

        public int? GradeLevel { get; set; }
    }
}
