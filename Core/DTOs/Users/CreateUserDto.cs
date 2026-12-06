using Core.Enums;
using System.ComponentModel.DataAnnotations;

namespace Core.DTOs.Users
{
    public class CreateUserDto
    {
        [Range(1, int.MaxValue)]
        public int EmployeeId { get; set; }

        [Required]
        [StringLength(50)]
        public string UserName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [StringLength(256)]
        public string Email { get; set; } = string.Empty;

        [Required]
        [StringLength(128, MinimumLength = 15)]
        public string Password { get; set; } = string.Empty;

        [EnumDataType(typeof(UserRole))]
        public UserRole Role { get; set; }
    }
}
