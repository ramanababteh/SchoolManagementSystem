using Core.Common.Pagination;
using Core.Enums;

namespace Core.DTOs.Attendance
{
    public class AttendanceQueryParameters : PaginationParameters
    {
        public int? StudentId { get; set; }
        public int? SectionId { get; set; }
        public DateOnly? AttendanceDate { get; set; }
        public AttendanceStatus? Status { get; set; }
    }
}
