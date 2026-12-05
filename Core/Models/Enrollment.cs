using Core.Enums;

namespace Core.Models
{
    public class Enrollment
    {
        public int Id { get; set; }

        public int StudentId { get; set; }

        public int SectionId { get; set; }

        public DateOnly EnrollmentDate { get; set; }

        public EnrollmentStatus Status { get; set; }

        public decimal? FinalAverage { get; set; }

        public ResultStatus? ResultStatus { get; set; }

        public bool IsApproved { get; set; }

        public int? ApprovedByEmployeeId { get; set; }

        public DateTime? ApprovedAt { get; set; }

        // Navigation Properties
        public Student Student { get; set; } = null!;

        public Section Section { get; set; } = null!;

        public Employee? ApprovedByEmployee { get; set; }

        public ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();

        public ICollection<Grade> Grades { get; set; } = new List<Grade>();

        public ICollection<Installment> Installments { get; set; } = new List<Installment>();
    }
}
