using Core.Enums;

namespace Core.DTOs.AcademicYears
{
    public class AcademicYearDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public AcademicPeriodStatus Status { get; set; }
    }
}
