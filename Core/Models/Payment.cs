using Core.Enums;


namespace Core.Models
{
    public class Payment
    {
        public int Id { get; set; }

        public int InstallmentId { get; set; }

        public decimal Amount { get; set; }

        public DateTime PaymentDate { get; set; }

        public PaymentMethod PaymentMethod { get; set; }

        public int ReceivedByEmployeeId { get; set; }

        // Navigation Properties
        public Installment Installment { get; set; } = null!;

        public Employee ReceivedByEmployee { get; set; } = null!;
    }
}
