using Core.Enums;

namespace Core.Models
{
    public class Employee
    {
        public int Id { get; set; }

        public int? UserId { get; set; }

        public string NationalId { get; set; } = string.Empty;

        public string FirstName { get; set; } = string.Empty;

        public string LastName { get; set; } = string.Empty;

        public string PhoneNumber { get; set; } = string.Empty;

        public DateOnly HireDate { get; set; }

        public Gender Gender { get; set; }

        public EmployeePosition Position { get; set; }

        public string? Specialization { get; set; }

        public bool IsActive { get; set; }

        // Navigation Properties
        public User? User { get; set; }

        public ICollection<ClassSubject> ClassSubjects { get; set; } = new List<ClassSubject>();

        public ICollection<Attendance> RecordedAttendances { get; set; } = new List<Attendance>();

        public ICollection<Grade> EnteredGrades { get; set; } = new List<Grade>();

        public ICollection<Enrollment> ApprovedEnrollments { get; set; } = new List<Enrollment>();

        public ICollection<Payment> ReceivedPayments { get; set; } = new List<Payment>();
    }
}
