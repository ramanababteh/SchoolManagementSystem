using System.ComponentModel.DataAnnotations;

namespace Core.DTOs.Installments
{
    public class CreateInstallmentDto
    {
        [Range(1, int.MaxValue)]
        public int EnrollmentId { get; set; }

        [Range(1, int.MaxValue)]
        public int InstallmentNumber { get; set; }

        [Range(typeof(decimal), "0.001", "9999999.999")]
        public decimal Amount { get; set; }

        [Required]
        public DateOnly? DueDate { get; set; }
    }
}
