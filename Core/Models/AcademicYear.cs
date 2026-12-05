using Core.Enums;

namespace Core.Models
{
    public class AcademicYear
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public DateOnly StartDate { get; set; }

        public DateOnly EndDate { get; set; }

        public AcademicPeriodStatus Status { get; set; }

        // Navigation Properties
        public ICollection<Semester> Semesters { get; set; } = new List<Semester>();

        public ICollection<Section> Sections { get; set; } = new List<Section>();
    }
}
