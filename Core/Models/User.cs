using Core.Enums;

namespace Core.Models
{
    public class User
    {
        public int Id { get; set; }

        public int EmployeeId { get; set; }

        public string UserName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string PasswordHash { get; set; } = string.Empty;

        public UserRole Role { get; set; }

        public bool IsActive { get; set; }

        // Navigation Property
        public Employee Employee { get; set; } = null!;
    }
}
