using Core.Enums;
using System.ComponentModel.DataAnnotations;

namespace Core.DTOs.Employees
{
    public class UpdateEmployeeDto
    {
        [Required]
        [StringLength(50)]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string LastName { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        public string PhoneNumber { get; set; } = string.Empty;

        [EnumDataType(typeof(EmployeePosition))]
        public EmployeePosition Position { get; set; }

        [StringLength(100)]
        public string? Specialization { get; set; }
    }
}
