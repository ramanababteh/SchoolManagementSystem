using Core.Enums;
using System.ComponentModel.DataAnnotations;

namespace Core.DTOs.Employees
{
    public class CreateEmployeeDto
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

        [EnumDataType(typeof(Gender))]
        public Gender Gender { get; set; }

        [Required]
        [StringLength(20)]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required]
        public DateOnly? HireDate { get; set; }

        [EnumDataType(typeof(EmployeePosition))]
        public EmployeePosition Position { get; set; }

        [StringLength(100)]
        public string? Specialization { get; set; }
    }
}
