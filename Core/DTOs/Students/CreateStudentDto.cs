using Core.Enums;
using System.ComponentModel.DataAnnotations;

namespace Core.DTOs.Students
{
    public class CreateStudentDto
    {
        [Required]
        [StringLength(20)]
        public string NationalId { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string LastName { get; set; } = string.Empty;

        [Required]
        public DateOnly? DateOfBirth { get; set; }

        [EnumDataType(typeof(Gender))]
        public Gender Gender { get; set; }

        [Required]
        [StringLength(250)]
        public string Address { get; set; } = string.Empty;

        [Range(1, int.MaxValue)]
        public int GuardianId { get; set; }

        [Required]
        [StringLength(50)]
        public string GuardianRelationship { get; set; } = string.Empty;

        [Required]
        public DateOnly? AdmissionDate { get; set; }
    }
}
