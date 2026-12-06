using Core.DTOs.Installments;
using Core.Models;

namespace Infrastructure.Mapping
{
    public static class InstallmentMapping
    {
        public static Installment ToEntity(this CreateInstallmentDto dto)
        {
            return new Installment
            {
                EnrollmentId = dto.EnrollmentId,
                InstallmentNumber = dto.InstallmentNumber,
                Amount = dto.Amount,
                DueDate = dto.DueDate!.Value
            };
        }

        public static InstallmentDto ToDto(this Installment installment)
        {
            return new InstallmentDto
            {
                Id = installment.Id,
                EnrollmentId = installment.EnrollmentId,
                InstallmentNumber = installment.InstallmentNumber,
                Amount = installment.Amount,
                DueDate = installment.DueDate,
                Status = installment.Status
            };
        }
    }
}
