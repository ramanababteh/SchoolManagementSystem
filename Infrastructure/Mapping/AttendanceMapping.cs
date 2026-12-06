using Core.DTOs.Attendance;
using Core.Models;

namespace Infrastructure.Mapping
{
    public static class AttendanceMapping
    {
        public static Attendance ToEntity(this CreateAttendanceDto dto, int recordedByEmployeeId)
        {
            return new Attendance
            {
                EnrollmentId = dto.EnrollmentId,
                AttendanceDate = dto.AttendanceDate!.Value,
                Status = dto.Status,
                RecordedByEmployeeId = recordedByEmployeeId
            };
        }

        public static AttendanceDto ToDto(this Attendance attendance)
        {
            return new AttendanceDto
            {
                Id = attendance.Id,
                EnrollmentId = attendance.EnrollmentId,
                AttendanceDate = attendance.AttendanceDate,
                Status = attendance.Status,
                RecordedByEmployeeId = attendance.RecordedByEmployeeId
            };
        }
    }
}
