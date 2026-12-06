using System.ComponentModel.DataAnnotations;

namespace Core.DTOs.Enrollments
{
    public class CreateEnrollmentDto
    {
        [Range(1, int.MaxValue)]
        public int StudentId { get; set; }

        [Range(1, int.MaxValue)]
        public int SectionId { get; set; }

        [Required]
        public DateOnly? EnrollmentDate { get; set; }
    }
}
