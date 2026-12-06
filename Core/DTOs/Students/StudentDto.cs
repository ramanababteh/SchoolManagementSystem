using Core.Enums;

namespace Core.DTOs.Students
{
    public class StudentDto
    {
        public int Id { get; set; }

        public string NationalId { get; set; } = string.Empty;

        public string FirstName { get; set; } = string.Empty;

        public string LastName { get; set; } = string.Empty;

        public DateOnly DateOfBirth { get; set; }

        public Gender Gender { get; set; }

        public string Address { get; set; } = string.Empty;

        public int GuardianId { get; set; }

        public string GuardianRelationship { get; set; } = string.Empty;

        public DateOnly AdmissionDate { get; set; }

        public StudentStatus Status { get; set; }
    }
}
