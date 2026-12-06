namespace Core.DTOs.Grades
{
    public class GradeDto
    {
        public int Id { get; set; }

        public int AssessmentId { get; set; }

        public int EnrollmentId { get; set; }

        public decimal Score { get; set; }

        public int EnteredByEmployeeId { get; set; }

        public DateTime EnteredAt { get; set; }
    }
}
