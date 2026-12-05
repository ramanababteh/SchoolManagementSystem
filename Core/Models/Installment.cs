using Core.Enums;

namespace Core.Models
{
    public class Installment
    {
        public int Id { get; set; }

        public int EnrollmentId { get; set; }

        public int InstallmentNumber { get; set; }

        public decimal Amount { get; set; }

        public DateOnly DueDate { get; set; }

        public InstallmentStatus Status { get; set; }

        // Navigation Properties
        public Enrollment Enrollment { get; set; } = null!;

        public ICollection<Payment> Payments { get; set; } = new List<Payment>();
    }
}
