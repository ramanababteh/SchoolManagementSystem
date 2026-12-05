namespace Core.Models
{
    public class Grade
    {
        public int Id { get; set; }

        public int AssessmentId { get; set; }

        public int EnrollmentId { get; set; }

        public decimal Score { get; set; }

        public int EnteredByEmployeeId { get; set; }

        public DateTime EnteredAt { get; set; }

        // Navigation Properties
        public Assessment Assessment { get; set; } = null!;

        public Enrollment Enrollment { get; set; } = null!;

        public Employee EnteredByEmployee { get; set; } = null!;
    }
}
