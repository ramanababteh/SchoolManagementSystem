using System.ComponentModel.DataAnnotations;

namespace Core.DTOs.Sections
{
    public class UpdateSectionDto
    {
        [Required]
        [StringLength(50)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string Hall { get; set; } = string.Empty;

        [Range(1, int.MaxValue)]
        public int Capacity { get; set; }
    }
}
