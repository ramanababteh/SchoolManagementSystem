using Core.Common.Exceptions;
using Core.Common.Pagination;
using Core.DTOs.AcademicYears;
using Core.Enums;
using Core.Interfaces.Repositories;
using Core.Interfaces.Services;
using Core.Models;
using Infrastructure.Mapping;

namespace Infrastructure.Services
{
    public class AcademicYearService : IAcademicYearService
    {
        private readonly IUnitOfWork _unitOfWork;

        public AcademicYearService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<AcademicYearDto> CreateAsync(CreateAcademicYearDto dto, CancellationToken cancellationToken = default)
        {
            if (dto.StartDate > dto.EndDate)
            {
                throw new BadRequestException("Start date cannot be after end date.");
            }

            bool exists = await _unitOfWork.AcademicYears.ExistsByNameAsync(dto.Name, cancellationToken);

            if (exists)
            {
                throw new ConflictException("An academic year with this name already exists.");
            }

            AcademicYear academicYear = dto.ToEntity();
            academicYear.Status = AcademicPeriodStatus.Planned;

            _unitOfWork.AcademicYears.Add(academicYear);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return academicYear.ToDto();
        }

        public async Task<AcademicYearDto> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            AcademicYear? academicYear = await _unitOfWork.AcademicYears.GetByIdAsync(id, cancellationToken);

            if (academicYear == null)
            {
                throw new NotFoundException($"Academic year with ID {id} was not found.");
            }

            return academicYear.ToDto();
        }

        public async Task<PagedResult<AcademicYearDto>> GetPagedAsync(AcademicYearQueryParameters parameters, CancellationToken cancellationToken = default)
        {
            PagedResult<AcademicYear> result = await _unitOfWork.AcademicYears.GetPagedAsync(parameters, cancellationToken);

            List<AcademicYearDto> academicYears = result.Items.Select(academicYear => academicYear.ToDto()).ToList();

            return PagedResult<AcademicYearDto>.Create(academicYears, result.TotalCount, parameters.PageNumber, parameters.PageSize);
        }

        public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            AcademicYear? academicYear = await _unitOfWork.AcademicYears.GetByIdAsync(id, cancellationToken);

            if (academicYear == null)
            {
                throw new NotFoundException($"Academic year with ID {id} was not found.");
            }

            bool hasRelatedRecords = await _unitOfWork.AcademicYears.HasSemestersOrSectionsAsync(id, cancellationToken);

            if (hasRelatedRecords)
            {
                throw new ConflictException("Cannot delete an academic year that has associated semesters or sections.");
            }

            _unitOfWork.AcademicYears.Delete(academicYear);

            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}
