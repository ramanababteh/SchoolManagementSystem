namespace Core.Models
{
    public class Section
    {
        public int Id { get; set; }

        public int AcademicYearId { get; set; }

        public string Name { get; set; } = string.Empty;

        public int GradeLevel { get; set; }

        public string Hall { get; set; } = string.Empty;

        public int Capacity { get; set; }

        // Navigation Properties
        public AcademicYear AcademicYear { get; set; } = null!;

        public ICollection<ClassSubject> ClassSubjects { get; set; } = new List<ClassSubject>();

        public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
    }
}
