using Core.Enums;

namespace Core.Models
{
    public class Semester
    {
        public int Id { get; set; }

        public int AcademicYearId { get; set; }

        public string Name { get; set; } = string.Empty;

        public DateOnly StartDate { get; set; }

        public DateOnly EndDate { get; set; }

        public AcademicPeriodStatus Status { get; set; }

        // Navigation Properties
        public AcademicYear AcademicYear { get; set; } = null!;

        public ICollection<ClassSubject> ClassSubjects { get; set; } = new List<ClassSubject>();
    }
}
