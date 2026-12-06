using Core.Enums;

namespace Core.DTOs.Enrollments
{
    public class EnrollmentDto
    {
        public int Id { get; set; }

        public int StudentId { get; set; }

        public int SectionId { get; set; }

        public DateOnly EnrollmentDate { get; set; }

        public EnrollmentStatus Status { get; set; }

        public decimal? FinalAverage { get; set; }

        public ResultStatus? ResultStatus { get; set; }

        public int? ApprovedByEmployeeId { get; set; }

        public DateTime? ApprovedAt { get; set; }
    }
}
