using Core.Enums;

namespace Core.DTOs.Users
{
    public class UserDto
    {
        public int Id { get; set; }

        public int EmployeeId { get; set; }

        public string UserName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public UserRole Role { get; set; }

        public bool IsActive { get; set; }
    }
}
