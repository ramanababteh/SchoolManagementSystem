using Core.Common.Exceptions;
using Core.Common.Pagination;
using Core.DTOs.Payments;
using Core.Enums;
using Core.Interfaces.Repositories;
using Core.Interfaces.Services;
using Core.Models;
using Infrastructure.Mapping;

namespace Infrastructure.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly IUnitOfWork _unitOfWork;

        public PaymentService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // TODO: Initially, until we add authentication & authorization, employee identity is passed as input.
        public async Task<PaymentDto> CreateAsync(CreatePaymentDto dto, int receivedByEmployeeId, CancellationToken cancellationToken = default)
        {
            Installment? installment = await _unitOfWork.Installments.GetByIdAsync(dto.InstallmentId, cancellationToken);

            if (installment == null)
            {
                throw new NotFoundException($"Installment with ID {dto.InstallmentId} was not found.");
            }

            decimal totalPaid = await _unitOfWork.Payments.GetTotalPaidAsync(dto.InstallmentId, cancellationToken);
            decimal remainingAmount = installment.Amount - totalPaid;

            if (remainingAmount <= 0)
            {
                throw new ConflictException("This installment has already been paid in full.");
            }

            if (dto.Amount > remainingAmount)
            {
                throw new ConflictException($"The payment amount exceeds the remaining balance of {remainingAmount}.");
            }

            Payment payment = dto.ToEntity(receivedByEmployeeId, DateTime.UtcNow);

            _unitOfWork.Payments.Add(payment);

            decimal totalPaidAfterPayment = totalPaid + dto.Amount;

            if (totalPaidAfterPayment >= installment.Amount)
            {
                installment.Status = InstallmentStatus.Paid;
            }
            else
            {
                installment.Status = InstallmentStatus.PartiallyPaid;
            }

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return payment.ToDto();
        }

        public async Task<PaymentDto> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            Payment? payment = await _unitOfWork.Payments.GetByIdAsync(id, cancellationToken);

            if (payment == null)
            {
                throw new NotFoundException($"Payment with ID {id} was not found.");
            }

            return payment.ToDto();
        }

        public async Task<PagedResult<PaymentDto>> GetPagedAsync(PaymentQueryParameters parameters, CancellationToken cancellationToken = default)
        {
            PagedResult<Payment> result = await _unitOfWork.Payments.GetPagedAsync(parameters, cancellationToken);

            List<PaymentDto> payments = result.Items.Select(payment => payment.ToDto()).ToList();

            return PagedResult<PaymentDto>.Create(payments, result.TotalCount, parameters.PageNumber, parameters.PageSize);
        }
    }
}
