using System.ComponentModel.DataAnnotations;

namespace Core.DTOs.Sections
{
    public class CreateSectionDto
    {
        [Range(1, int.MaxValue)]
        public int AcademicYearId { get; set; }

        [Required]
        [StringLength(50)]
        public string Name { get; set; } = string.Empty;

        [Range(1, 12)]
        public int GradeLevel { get; set; }

        [Required]
        [StringLength(50)]
        public string Hall { get; set; } = string.Empty;

        [Range(1, int.MaxValue)]
        public int Capacity { get; set; }
    }
}
