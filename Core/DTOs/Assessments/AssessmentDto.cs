using Core.Enums;

namespace Core.DTOs.Assessments
{
    public class AssessmentDto
    {
        public int Id { get; set; }

        public int ClassSubjectId { get; set; }

        public string Title { get; set; } = string.Empty;

        public AssessmentType Type { get; set; }

        public decimal MaxScore { get; set; }

        public decimal Weight { get; set; }

        public DateOnly AssessmentDate { get; set; }
    }
}
