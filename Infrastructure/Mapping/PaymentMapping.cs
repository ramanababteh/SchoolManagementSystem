using Core.DTOs.Payments;
using Core.Models;

namespace Infrastructure.Mapping
{
    public static class PaymentMapping
    {
        public static Payment ToEntity(this CreatePaymentDto dto, int receivedByEmployeeId, DateTime paymentDate)
        {
            return new Payment
            {
                InstallmentId = dto.InstallmentId,
                Amount = dto.Amount,
                PaymentMethod = dto.PaymentMethod,
                ReceivedByEmployeeId = receivedByEmployeeId,
                PaymentDate = paymentDate
            };
        }

        public static PaymentDto ToDto(this Payment payment)
        {
            return new PaymentDto
            {
                Id = payment.Id,
                InstallmentId = payment.InstallmentId,
                Amount = payment.Amount,
                PaymentDate = payment.PaymentDate,
                PaymentMethod = payment.PaymentMethod,
                ReceivedByEmployeeId = payment.ReceivedByEmployeeId
            };
        }
    }
}
