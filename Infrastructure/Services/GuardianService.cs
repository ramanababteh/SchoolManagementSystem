using Core.Common.Exceptions;
using Core.Common.Pagination;
using Core.DTOs.Guardians;
using Core.Interfaces.Repositories;
using Core.Interfaces.Services;
using Core.Models;
using Infrastructure.Mapping;

namespace Infrastructure.Services
{
    public class GuardianService : IGuardianService
    {
        private readonly IUnitOfWork _unitOfWork;

        public GuardianService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<GuardianDto> CreateAsync(CreateGuardianDto dto, CancellationToken cancellationToken = default)
        {
            bool exists = await _unitOfWork.Guardians.ExistsByNationalIdAsync(dto.NationalId, cancellationToken);

            if (exists)
            {
                throw new ConflictException("A guardian with this National ID already exists.");
            }

            Guardian guardian = dto.ToEntity();

            _unitOfWork.Guardians.Add(guardian);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return guardian.ToDto();
        }

        public async Task<GuardianDto> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            Guardian? guardian = await _unitOfWork.Guardians.GetByIdAsync(id, cancellationToken);

            if (guardian == null)
            {
                throw new NotFoundException($"Guardian with ID {id} was not found.");
            }

            return guardian.ToDto();
        }

        public async Task<PagedResult<GuardianDto>> GetPagedAsync(PaginationParameters parameters, CancellationToken cancellationToken = default)
        {
            PagedResult<Guardian> result = await _unitOfWork.Guardians.GetPagedAsync(parameters, cancellationToken);

            List<GuardianDto> guardians = result.Items.Select(guardian => guardian.ToDto()).ToList();

            return PagedResult<GuardianDto>.Create(guardians, result.TotalCount, parameters.PageNumber, parameters.PageSize);
        }

        public async Task<GuardianDto> UpdateAsync(int id, UpdateGuardianDto dto, CancellationToken cancellationToken = default)
        {
            Guardian? guardian = await _unitOfWork.Guardians.GetByIdAsync(id, cancellationToken);

            if (guardian == null)
            {
                throw new NotFoundException($"Guardian with ID {id} was not found.");
            }

            guardian.UpdateEntity(dto);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return guardian.ToDto();
        }

        public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            Guardian? guardian = await _unitOfWork.Guardians.GetByIdAsync(id, cancellationToken);

            if (guardian == null)
            {
                throw new NotFoundException($"Guardian with ID {id} was not found.");
            }

            bool hasStudents = await _unitOfWork.Guardians.HasStudentsAsync(id, cancellationToken);

            if (hasStudents)
            {
                throw new ConflictException("Cannot delete a guardian who has associated students.");
            }

            _unitOfWork.Guardians.Delete(guardian);

            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}
