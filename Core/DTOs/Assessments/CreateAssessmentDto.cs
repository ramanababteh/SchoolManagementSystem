using Core.Enums;
using System.ComponentModel.DataAnnotations;

namespace Core.DTOs.Assessments
{
    public class CreateAssessmentDto
    {
        [Range(1, int.MaxValue)]
        public int ClassSubjectId { get; set; }

        [Required]
        [StringLength(100)]
        public string Title { get; set; } = string.Empty;

        [EnumDataType(typeof(AssessmentType))]
        public AssessmentType Type { get; set; }

        [Range(typeof(decimal), "0.01", "999.99")]
        public decimal MaxScore { get; set; }

        [Range(typeof(decimal), "0.01", "100")]
        public decimal Weight { get; set; }

        [Required]
        public DateOnly? AssessmentDate { get; set; }
    }
}
