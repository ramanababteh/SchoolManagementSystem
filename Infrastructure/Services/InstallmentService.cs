using Core.Common.Exceptions;
using Core.Common.Pagination;
using Core.DTOs.Installments;
using Core.Enums;
using Core.Interfaces.Repositories;
using Core.Interfaces.Services;
using Core.Models;
using Infrastructure.Mapping;

namespace Infrastructure.Services
{
    public class InstallmentService : IInstallmentService
    {
        private readonly IUnitOfWork _unitOfWork;

        public InstallmentService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<InstallmentDto> CreateAsync(CreateInstallmentDto dto, CancellationToken cancellationToken = default)
        {
            Enrollment? enrollment = await _unitOfWork.Enrollments.GetByIdAsync(dto.EnrollmentId, cancellationToken);

            if (enrollment == null)
            {
                throw new NotFoundException($"Enrollment with ID {dto.EnrollmentId} was not found.");
            }

            if (enrollment.Status != EnrollmentStatus.Active)
            {
                throw new ConflictException("Installments can only be created for active enrollments.");
            }

            bool installmentExists = await _unitOfWork.Installments.ExistsAsync(dto.EnrollmentId, dto.InstallmentNumber, cancellationToken);

            if (installmentExists)
            {
                throw new ConflictException("This installment number already exists for this enrollment.");
            }

            Installment installment = dto.ToEntity();
            installment.Status = InstallmentStatus.Pending;

            _unitOfWork.Installments.Add(installment);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return installment.ToDto();
        }

        public async Task<InstallmentDto> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            Installment? installment = await _unitOfWork.Installments.GetByIdAsync(id, cancellationToken);

            if (installment == null)
            {
                throw new NotFoundException($"Installment with ID {id} was not found.");
            }

            return installment.ToDto();
        }

        public async Task<PagedResult<InstallmentDto>> GetPagedAsync(InstallmentQueryParameters parameters, CancellationToken cancellationToken = default)
        {
            PagedResult<Installment> result = await _unitOfWork.Installments.GetPagedAsync(parameters, cancellationToken);

            List<InstallmentDto> installments = result.Items.Select(installment => installment.ToDto()).ToList();

            return PagedResult<InstallmentDto>.Create(installments, result.TotalCount, parameters.PageNumber, parameters.PageSize);
        }

        public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            Installment? installment = await _unitOfWork.Installments.GetByIdAsync(id, cancellationToken);

            if (installment == null)
            {
                throw new NotFoundException($"Installment with ID {id} was not found.");
            }

            bool hasPayments = await _unitOfWork.Installments.HasPaymentsAsync(id, cancellationToken);

            if (hasPayments)
            {
                throw new ConflictException("An installment with recorded payments cannot be deleted.");
            }

            _unitOfWork.Installments.Delete(installment);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}
