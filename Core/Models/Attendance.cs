using Core.Enums;

namespace Core.Models
{
    public class Attendance
    {
        public int Id { get; set; }

        public int EnrollmentId { get; set; }

        public DateOnly AttendanceDate { get; set; }

        public AttendanceStatus Status { get; set; }

        public int RecordedByEmployeeId { get; set; }

        // Navigation Properties
        public Enrollment Enrollment { get; set; } = null!;

        public Employee RecordedByEmployee { get; set; } = null!;
    }
}
