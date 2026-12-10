using Core.Common.Exceptions;
using Core.Common.Pagination;
using Core.DTOs.ClassSubjects;
using Core.Enums;
using Core.Interfaces.Repositories;
using Core.Interfaces.Services;
using Core.Models;
using Infrastructure.Mapping;

namespace Infrastructure.Services
{
    public class ClassSubjectService : IClassSubjectService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ClassSubjectService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ClassSubjectDto> CreateAsync(CreateClassSubjectDto dto, CancellationToken cancellationToken = default)
        {
            Subject? subject = await _unitOfWork.Subjects.GetByIdAsync(dto.SubjectId, cancellationToken);

            if (subject == null)
            {
                throw new NotFoundException($"Subject with ID {dto.SubjectId} was not found.");
            }

            Section? section = await _unitOfWork.Sections.GetByIdAsync(dto.SectionId, cancellationToken);

            if (section == null)
            {
                throw new NotFoundException($"Section with ID {dto.SectionId} was not found.");
            }

            Semester? semester = await _unitOfWork.Semesters.GetByIdAsync(dto.SemesterId, cancellationToken);

            if (semester == null)
            {
                throw new NotFoundException($"Semester with ID {dto.SemesterId} was not found.");
            }

            Employee? employee = await _unitOfWork.Employees.GetByIdAsync(dto.EmployeeId, cancellationToken);

            if (employee == null)
            {
                throw new NotFoundException($"Employee with ID {dto.EmployeeId} was not found.");
            }

            if (!employee.IsActive || employee.Position != EmployeePosition.Teacher)
            {
                throw new ConflictException("The assigned employee must be an active teacher.");
            }

            if (section.AcademicYearId != semester.AcademicYearId)
            {
                throw new BadRequestException("The section and semester must belong to the same academic year.");
            }

            bool classSubjectExists = await _unitOfWork.ClassSubjects.ExistsAsync(dto.SubjectId, dto.SectionId, dto.SemesterId, cancellationToken: cancellationToken);

            if (classSubjectExists)
            {
                throw new ConflictException("This subject is already assigned to the section in the selected semester.");
            }

            ClassSubject classSubject = dto.ToEntity();

            _unitOfWork.ClassSubjects.Add(classSubject);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return classSubject.ToDto();
        }

        public async Task<ClassSubjectDto> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            ClassSubject? classSubject = await _unitOfWork.ClassSubjects.GetByIdAsync(id, cancellationToken);

            if (classSubject == null)
            {
                throw new NotFoundException($"Class subject with ID {id} was not found.");
            }

            return classSubject.ToDto();
        }

        public async Task<PagedResult<ClassSubjectDto>> GetPagedAsync(ClassSubjectQueryParameters parameters, CancellationToken cancellationToken = default)
        {
            PagedResult<ClassSubject> result = await _unitOfWork.ClassSubjects.GetPagedAsync(parameters, cancellationToken);

            List<ClassSubjectDto> classSubjects = result.Items.Select(classSubject => classSubject.ToDto()).ToList();

            return PagedResult<ClassSubjectDto>.Create(classSubjects, result.TotalCount, parameters.PageNumber, parameters.PageSize);
        }

        public async Task<ClassSubjectDto> UpdateAsync(int id, UpdateClassSubjectDto dto, CancellationToken cancellationToken = default)
        {
            ClassSubject? classSubject = await _unitOfWork.ClassSubjects.GetByIdAsync(id, cancellationToken);

            if (classSubject == null)
            {
                throw new NotFoundException($"Class subject with ID {id} was not found.");
            }

            Employee? employee = await _unitOfWork.Employees.GetByIdAsync(dto.EmployeeId, cancellationToken);

            if (employee == null)
            {
                throw new NotFoundException($"Employee with ID {dto.EmployeeId} was not found.");
            }

            if (!employee.IsActive || employee.Position != EmployeePosition.Teacher)
            {
                throw new ConflictException("The assigned employee must be an active teacher.");
            }

            classSubject.UpdateEntity(dto);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return classSubject.ToDto();
        }

        public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            ClassSubject? classSubject = await _unitOfWork.ClassSubjects.GetByIdAsync(id, cancellationToken);

            if (classSubject == null)
            {
                throw new NotFoundException($"Class subject with ID {id} was not found.");
            }

            bool hasAssessments = await _unitOfWork.ClassSubjects.HasAssessmentsAsync(id, cancellationToken);

            if (hasAssessments)
            {
                throw new ConflictException("Cannot delete a class subject that has associated assessments.");
            }

            _unitOfWork.ClassSubjects.Delete(classSubject);

            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}
