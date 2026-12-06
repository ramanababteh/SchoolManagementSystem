using Core.Enums;
using System.ComponentModel.DataAnnotations;

namespace Core.DTOs.Attendance
{
    public class CreateAttendanceDto
    {
        [Range(1, int.MaxValue)]
        public int EnrollmentId { get; set; }

        [Required]
        public DateOnly? AttendanceDate { get; set; }

        [EnumDataType(typeof(AttendanceStatus))]
        public AttendanceStatus Status { get; set; }
    }
}
