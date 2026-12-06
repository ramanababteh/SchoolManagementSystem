using System.ComponentModel.DataAnnotations;

namespace Core.DTOs.Semesters
{
    public class CreateSemesterDto
    {
        [Range(1, int.MaxValue)]
        public int AcademicYearId { get; set; }

        [Required]
        [StringLength(50)]
        public string Name { get; set; } = string.Empty;

        [Required]
        public DateOnly? StartDate { get; set; }

        [Required]
        public DateOnly? EndDate { get; set; }
    }
}
