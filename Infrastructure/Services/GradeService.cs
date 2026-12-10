using Core.Common.Exceptions;
using Core.Common.Pagination;
using Core.DTOs.Grades;
using Core.Enums;
using Core.Interfaces.Repositories;
using Core.Interfaces.Services;
using Core.Models;
using Infrastructure.Mapping;

namespace Infrastructure.Services
{
    public class GradeService : IGradeService
    {
        private readonly IUnitOfWork _unitOfWork;

        public GradeService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // TODO: Initially, until we add authentication & authorization, employee identity is passed as input.
        public async Task<GradeDto> CreateAsync(CreateGradeDto dto, int enteredByEmployeeId, CancellationToken cancellationToken = default)
        {
            Assessment? assessment = await _unitOfWork.Assessments.GetByIdAsync(dto.AssessmentId, cancellationToken);

            if (assessment == null)
            {
                throw new NotFoundException($"Assessment with ID {dto.AssessmentId} was not found.");
            }

            Enrollment? enrollment = await _unitOfWork.Enrollments.GetByIdAsync(dto.EnrollmentId, cancellationToken);

            if (enrollment == null)
            {
                throw new NotFoundException($"Enrollment with ID {dto.EnrollmentId} was not found.");
            }

            if (enrollment.Status != EnrollmentStatus.Active)
            {
                throw new ConflictException("Grades can only be entered for active enrollments.");
            }

            ClassSubject? classSubject = await _unitOfWork.ClassSubjects.GetByIdAsync(assessment.ClassSubjectId, cancellationToken);

            if (classSubject == null)
            {
                throw new NotFoundException($"ClassSubject with ID {assessment.ClassSubjectId} was not found.");
            }

            if (classSubject.SectionId != enrollment.SectionId)
            {
                throw new ConflictException("The assessment does not belong to the student's enrolled section.");
            }

            if (dto.Score > assessment.MaxScore)
            {
                throw new ConflictException("The score cannot exceed the assessment's maximum score.");
            }

            Employee? employee = await _unitOfWork.Employees.GetByIdAsync(enteredByEmployeeId, cancellationToken);

            if (employee == null || !employee.IsActive || employee.Position != EmployeePosition.Teacher)
            {
                throw new ConflictException("Only active teachers can enter grades.");
            }

            if (classSubject.EmployeeId != enteredByEmployeeId)
            {
                throw new ConflictException("Only the teacher assigned to this class subject can enter grades.");
            }

            bool gradeExists = await _unitOfWork.Grades.ExistsAsync(dto.AssessmentId, dto.EnrollmentId, cancellationToken);

            if (gradeExists)
            {
                throw new ConflictException("A grade already exists for this assessment and enrollment.");
            }

            Grade grade = dto.ToEntity(enteredByEmployeeId, DateTime.UtcNow);

            _unitOfWork.Grades.Add(grade);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return grade.ToDto();
        }

        public async Task<GradeDto> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            Grade? grade = await _unitOfWork.Grades.GetByIdAsync(id, cancellationToken);

            if (grade == null)
            {
                throw new NotFoundException($"Grade with ID {id} was not found.");
            }

            return grade.ToDto();
        }

        public async Task<PagedResult<GradeDto>> GetPagedAsync(GradeQueryParameters parameters, CancellationToken cancellationToken = default)
        {
            PagedResult<Grade> result = await _unitOfWork.Grades.GetPagedAsync(parameters, cancellationToken);

            List<GradeDto> grades = result.Items.Select(grade => grade.ToDto()).ToList();

            return PagedResult<GradeDto>.Create(grades, result.TotalCount, parameters.PageNumber, parameters.PageSize);
        }

        // TODO: Initially, until we add authentication & authorization, employee identity is passed as input.
        public async Task<GradeDto> UpdateAsync(int id, UpdateGradeDto dto, int enteredByEmployeeId, CancellationToken cancellationToken = default)
        {
            Grade? grade = await _unitOfWork.Grades.GetByIdAsync(id, cancellationToken);

            if (grade == null)
            {
                throw new NotFoundException($"Grade with ID {id} was not found.");
            }

            Enrollment? enrollment = await _unitOfWork.Enrollments.GetByIdAsync(grade.EnrollmentId, cancellationToken);

            if (enrollment == null)
            {
                throw new NotFoundException($"Enrollment with ID {grade.EnrollmentId} was not found.");
            }

            if (enrollment.Status != EnrollmentStatus.Active)
            {
                throw new ConflictException("Grades can only be updated for active enrollments.");
            }

            Assessment? assessment = await _unitOfWork.Assessments.GetByIdAsync(grade.AssessmentId, cancellationToken);

            if (assessment == null)
            {
                throw new NotFoundException($"Assessment with ID {grade.AssessmentId} was not found.");
            }

            if (dto.Score > assessment.MaxScore)
            {
                throw new ConflictException("The score cannot exceed the assessment's maximum score.");
            }

            ClassSubject? classSubject = await _unitOfWork.ClassSubjects.GetByIdAsync(assessment.ClassSubjectId, cancellationToken);

            if (classSubject == null)
            {
                throw new NotFoundException($"ClassSubject with ID {assessment.ClassSubjectId} was not found.");
            }

            if (classSubject.EmployeeId != enteredByEmployeeId)
            {
                throw new ConflictException("Only the teacher assigned to this class subject can update grades.");
            }

            Employee? employee = await _unitOfWork.Employees.GetByIdAsync(enteredByEmployeeId, cancellationToken);

            if (employee == null || !employee.IsActive || employee.Position != EmployeePosition.Teacher)
            {
                throw new ConflictException("Only active teachers can update grades.");
            }

            grade.UpdateEntity(dto);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return grade.ToDto();
        }
    }
}
