using Core.Enums;

namespace Core.Models
{
    public class Assessment
    {
        public int Id { get; set; }

        public int ClassSubjectId { get; set; }

        public string Title { get; set; } = string.Empty;

        public AssessmentType Type { get; set; }

        public decimal MaxScore { get; set; }

        public decimal Weight { get; set; }

        public DateOnly AssessmentDate { get; set; }

        // Navigation Properties
        public ClassSubject ClassSubject { get; set; } = null!;

        public ICollection<Grade> Grades { get; set; } = new List<Grade>();
    }
}
