using System.ComponentModel.DataAnnotations;

namespace Core.DTOs.Students
{
    public class UpdateStudentDto
    {
        [Required]
        [StringLength(50)]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string LastName { get; set; } = string.Empty;

        [Required]
        [StringLength(250)]
        public string Address { get; set; } = string.Empty;

        [Range(1, int.MaxValue)]
        public int GuardianId { get; set; }

        [Required]
        [StringLength(50)]
        public string GuardianRelationship { get; set; } = string.Empty;
    }
}
