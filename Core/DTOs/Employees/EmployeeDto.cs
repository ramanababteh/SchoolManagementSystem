using Core.Enums;

namespace Core.DTOs.Employees
{
    public class EmployeeDto
    {
        public int Id { get; set; }

        public string NationalId { get; set; } = string.Empty;

        public string FirstName { get; set; } = string.Empty;

        public string LastName { get; set; } = string.Empty;

        public Gender Gender { get; set; }

        public string PhoneNumber { get; set; } = string.Empty;

        public DateOnly HireDate { get; set; }

        public EmployeePosition Position { get; set; }

        public string? Specialization { get; set; }

        public bool IsActive { get; set; }

        public int? UserId { get; set; }
    }
}
