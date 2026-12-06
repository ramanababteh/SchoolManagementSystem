using Core.Enums;
using System.ComponentModel.DataAnnotations;

namespace Core.DTOs.Users
{
    public class UpdateUserDto
    {
        [Required]
        [StringLength(50)]
        public string UserName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [StringLength(256)]
        public string Email { get; set; } = string.Empty;

        [EnumDataType(typeof(UserRole))]
        public UserRole Role { get; set; }
    }
}
