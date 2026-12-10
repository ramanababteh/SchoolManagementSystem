using Core.Enums;
using System.ComponentModel.DataAnnotations;

namespace Core.DTOs.Payments
{
    public class CreatePaymentDto
    {
        [Range(1, int.MaxValue)]
        public int InstallmentId { get; set; }


        [Range(typeof(decimal), "0.001", "9999999.999")]
        public decimal Amount { get; set; }


        [EnumDataType(typeof(PaymentMethod))]
        public PaymentMethod PaymentMethod { get; set; }
    }
}
