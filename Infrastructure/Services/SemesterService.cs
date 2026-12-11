using Core.Common.Exceptions;
using Core.Common.Pagination;
using Core.DTOs.Semesters;
using Core.Enums;
using Core.Interfaces.Repositories;
using Core.Interfaces.Services;
using Core.Models;
using Infrastructure.Mapping;

namespace Infrastructure.Services
{
    public class SemesterService : ISemesterService
    {
        private readonly IUnitOfWork _unitOfWork;

        public SemesterService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<SemesterDto> CreateAsync(CreateSemesterDto dto, CancellationToken cancellationToken = default)
        {
            if (dto.StartDate == null || dto.EndDate == null)
            {
                throw new BadRequestException("Semester start and end dates are required.");
            }

            if (dto.StartDate.Value > dto.EndDate.Value)
            {
                throw new BadRequestException("Semester start date cannot be after its end date.");
            }

            AcademicYear? academicYear = await _unitOfWork.AcademicYears.GetByIdAsync(dto.AcademicYearId, cancellationToken);

            if (academicYear == null)
            {
                throw new NotFoundException($"Academic year with ID {dto.AcademicYearId} was not found.");
            }

            if (academicYear.Status == AcademicPeriodStatus.Completed)
            {
                throw new ConflictException("Cannot create a semester under a completed academic year.");
            }

            if (dto.StartDate.Value < academicYear.StartDate || dto.EndDate.Value > academicYear.EndDate)
            {
                throw new BadRequestException("Semester dates must be within the academic year's date range.");
            }

            Semester semester = dto.ToEntity();
            semester.Status = AcademicPeriodStatus.Planned;

            _unitOfWork.Semesters.Add(semester);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return semester.ToDto();
        }

        public async Task<SemesterDto> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            Semester? semester = await _unitOfWork.Semesters.GetByIdAsync(id, cancellationToken);

            if (semester == null)
            {
                throw new NotFoundException($"Semester with ID {id} was not found.");
            }

            return semester.ToDto();
        }

        public async Task<PagedResult<SemesterDto>> GetPagedAsync(SemesterQueryParameters parameters, CancellationToken cancellationToken = default)
        {
            PagedResult<Semester> result = await _unitOfWork.Semesters.GetPagedAsync(parameters, cancellationToken);

            List<SemesterDto> semesters = result.Items.Select(semester => semester.ToDto()).ToList();

            return PagedResult<SemesterDto>.Create(semesters, result.TotalCount, parameters.PageNumber, parameters.PageSize);
        }

        public async Task UpdateStatusAsync(int id, UpdateSemesterStatusDto dto, CancellationToken cancellationToken = default)
        {
            Semester? semester = await _unitOfWork.Semesters.GetByIdAsync(id, cancellationToken);

            if (semester == null)
            {
                throw new NotFoundException($"Semester with ID {id} was not found.");
            }

            AcademicYear? academicYear = await _unitOfWork.AcademicYears.GetByIdAsync(semester.AcademicYearId, cancellationToken);

            if (academicYear == null)
            {
                throw new NotFoundException($"Academic year with ID {semester.AcademicYearId} was not found.");
            }

            List<Semester> semesters = await _unitOfWork.Semesters.GetByAcademicYearIdAsync(semester.AcademicYearId, cancellationToken);

            if (dto.Status == AcademicPeriodStatus.Active)
            {
                foreach (Semester currentSemester in semesters)
                {
                    if (currentSemester.Id != id && currentSemester.Status == AcademicPeriodStatus.Active)
                    {
                        throw new ConflictException("Another semester is already active in this academic year.");
                    }
                }
            }

            semester.Status = dto.Status;

            UpdateAcademicYearStatus(academicYear, semesters);

            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            Semester? semester = await _unitOfWork.Semesters.GetByIdAsync(id, cancellationToken);

            if (semester == null)
            {
                throw new NotFoundException($"Semester with ID {id} was not found.");
            }

            bool hasClassSubjects = await _unitOfWork.Semesters.HasClassSubjectsAsync(id, cancellationToken);

            if (hasClassSubjects)
            {
                throw new ConflictException("Cannot delete a semester that has associated class subjects.");
            }

            _unitOfWork.Semesters.Delete(semester);

            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        private static void UpdateAcademicYearStatus(AcademicYear academicYear, List<Semester> semesters)
        {
            bool allPlanned = true;
            bool allCompleted = true;

            foreach (Semester semester in semesters)
            {
                if (semester.Status != AcademicPeriodStatus.Planned)
                {
                    allPlanned = false;
                }

                if (semester.Status != AcademicPeriodStatus.Completed)
                {
                    allCompleted = false;
                }
            }

            if (allPlanned)
            {
                academicYear.Status = AcademicPeriodStatus.Planned;
            }
            else if (allCompleted)
            {
                academicYear.Status = AcademicPeriodStatus.Completed;
            }
            else
            {
                academicYear.Status = AcademicPeriodStatus.Active;
            }
        }
    }
}
