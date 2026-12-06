using System.ComponentModel.DataAnnotations;

namespace Core.DTOs.Users
{
    public class ChangePasswordDto
    {
        [Required]
        [StringLength(128)]
        public string CurrentPassword { get; set; } = string.Empty;

        [Required]
        [StringLength(128, MinimumLength = 15)]
        public string NewPassword { get; set; } = string.Empty;
    }
}
