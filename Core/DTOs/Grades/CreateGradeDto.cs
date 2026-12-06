using System.ComponentModel.DataAnnotations;

namespace Core.DTOs.Grades
{
    public class CreateGradeDto
    {
        [Range(1, int.MaxValue)]
        public int AssessmentId { get; set; }

        [Range(1, int.MaxValue)]
        public int EnrollmentId { get; set; }

        [Range(typeof(decimal), "0", "999.99")]
        public decimal Score { get; set; }
    }
}
