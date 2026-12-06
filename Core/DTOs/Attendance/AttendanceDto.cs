using Core.Enums;

namespace Core.DTOs.Attendance
{
    public class AttendanceDto
    {
        public int Id { get; set; }

        public int EnrollmentId { get; set; }

        public DateOnly AttendanceDate { get; set; }

        public AttendanceStatus Status { get; set; }

        public int RecordedByEmployeeId { get; set; }
    }
}
