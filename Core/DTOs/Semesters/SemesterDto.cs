using Core.Enums;

namespace Core.DTOs.Semesters
{
    public class SemesterDto
    {
        public int Id { get; set; }
        public int AcademicYearId { get; set; }
        public string Name { get; set; } = string.Empty;
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public AcademicPeriodStatus Status { get; set; }
    }
}
