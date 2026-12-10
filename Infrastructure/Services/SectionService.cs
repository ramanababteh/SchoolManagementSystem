using Core.Common.Exceptions;
using Core.Common.Pagination;
using Core.DTOs.Sections;
using Core.Interfaces.Repositories;
using Core.Interfaces.Services;
using Core.Models;
using Infrastructure.Mapping;

namespace Infrastructure.Services
{
    public class SectionService : ISectionService
    {
        private readonly IUnitOfWork _unitOfWork;

        public SectionService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<SectionDto> CreateAsync(CreateSectionDto dto, CancellationToken cancellationToken = default)
        {
            AcademicYear? academicYear = await _unitOfWork.AcademicYears.GetByIdAsync(dto.AcademicYearId, cancellationToken);

            if (academicYear == null)
            {
                throw new NotFoundException($"Academic year with ID {dto.AcademicYearId} was not found.");
            }

            bool sectionExists = await _unitOfWork.Sections.ExistsAsync(dto.AcademicYearId, dto.GradeLevel, dto.Name, cancellationToken: cancellationToken);

            if (sectionExists)
            {
                throw new ConflictException("A section with the same name already exists in this academic year and grade level.");
            }

            Section section = dto.ToEntity();

            _unitOfWork.Sections.Add(section);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return section.ToDto();
        }

        public async Task<SectionDto> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            Section? section = await _unitOfWork.Sections.GetByIdAsync(id, cancellationToken);

            if (section == null)
            {
                throw new NotFoundException($"Section with ID {id} was not found.");
            }

            return section.ToDto();
        }

        public async Task<PagedResult<SectionDto>> GetPagedAsync(SectionQueryParameters parameters, CancellationToken cancellationToken = default)
        {
            PagedResult<Section> result = await _unitOfWork.Sections.GetPagedAsync(parameters, cancellationToken);

            List<SectionDto> sections = result.Items.Select(section => section.ToDto()).ToList();

            return PagedResult<SectionDto>.Create(sections, result.TotalCount, parameters.PageNumber, parameters.PageSize);
        }

        public async Task<SectionDto> UpdateAsync(int id, UpdateSectionDto dto, CancellationToken cancellationToken = default)
        {
            Section? section = await _unitOfWork.Sections.GetByIdAsync(id, cancellationToken);

            if (section == null)
            {
                throw new NotFoundException($"Section with ID {id} was not found.");
            }

            bool sectionExists = await _unitOfWork.Sections.ExistsAsync(section.AcademicYearId, section.GradeLevel, dto.Name, id, cancellationToken);

            if (sectionExists)
            {
                throw new ConflictException("A section with the same name already exists in this academic year and grade level.");
            }

            int activeEnrollmentCount = await _unitOfWork.Sections.GetActiveEnrollmentCountAsync(id, cancellationToken);

            if (dto.Capacity < activeEnrollmentCount)
            {
                throw new ConflictException("Section capacity cannot be less than its current active enrollment count.");
            }

            section.UpdateEntity(dto);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return section.ToDto();
        }

        public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            Section? section = await _unitOfWork.Sections.GetByIdAsync(id, cancellationToken);

            if (section == null)
            {
                throw new NotFoundException($"Section with ID {id} was not found.");
            }

            bool hasEnrollmentsOrClassSubjects = await _unitOfWork.Sections.HasEnrollmentsOrClassSubjectsAsync(id, cancellationToken);

            if (hasEnrollmentsOrClassSubjects)
            {
                throw new ConflictException("Cannot delete a section that has enrollments or class subjects.");
            }

            _unitOfWork.Sections.Delete(section);

            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}
