namespace Core.Models
{
    public class ClassSubject
    {
        public int Id { get; set; }

        public int SubjectId { get; set; }

        public int SectionId { get; set; }

        public int SemesterId { get; set; }

        public int EmployeeId { get; set; }

        // Navigation Properties
        public Subject Subject { get; set; } = null!;

        public Section Section { get; set; } = null!;

        public Semester Semester { get; set; } = null!;

        public Employee Employee { get; set; } = null!;

        public ICollection<Assessment> Assessments { get; set; } = new List<Assessment>();
    }
}
