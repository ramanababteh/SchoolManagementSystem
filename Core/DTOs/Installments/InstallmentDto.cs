using Core.Enums;

namespace Core.DTOs.Installments
{
    public class InstallmentDto
    {
        public int Id { get; set; }

        public int EnrollmentId { get; set; }

        public int InstallmentNumber { get; set; }

        public decimal Amount { get; set; }

        public DateOnly DueDate { get; set; }

        public InstallmentStatus Status { get; set; }
    }
}
