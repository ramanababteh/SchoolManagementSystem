using System.ComponentModel.DataAnnotations;

namespace Core.DTOs.Subjects
{
    public class CreateSubjectDto
    {
        [Required]
        [StringLength(20)]
        public string Code { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;
    }
}
