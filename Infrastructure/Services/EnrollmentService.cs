using Core.Common.Exceptions;
using Core.Common.Pagination;
using Core.DTOs.Enrollments;
using Core.Enums;
using Core.Interfaces.Repositories;
using Core.Interfaces.Services;
using Core.Models;
using Infrastructure.Mapping;

namespace Infrastructure.Services
{
    public class EnrollmentService : IEnrollmentService
    {
        private readonly IUnitOfWork _unitOfWork;

        public EnrollmentService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<EnrollmentDto> CreateAsync(CreateEnrollmentDto dto, CancellationToken cancellationToken = default)
        {
            Student? student = await _unitOfWork.Students.GetByIdAsync(dto.StudentId, cancellationToken);

            if (student == null)
            {
                throw new NotFoundException($"Student with ID {dto.StudentId} was not found.");
            }

            if (student.Status != StudentStatus.Active)
            {
                throw new ConflictException("Cannot enroll a student who is not active.");
            }

            Section? section = await _unitOfWork.Sections.GetByIdAsync(dto.SectionId, cancellationToken);

            if (section == null)
            {
                throw new NotFoundException($"Section with ID {dto.SectionId} was not found.");
            }

            bool enrollmentExists = await _unitOfWork.Enrollments.ExistsAsync(dto.StudentId, dto.SectionId, cancellationToken);

            if (enrollmentExists)
            {
                throw new ConflictException("This student is already enrolled in this section.");
            }

            int activeEnrollmentCount = await _unitOfWork.Sections.GetActiveEnrollmentCountAsync(dto.SectionId, cancellationToken);

            if (activeEnrollmentCount >= section.Capacity)
            {
                throw new ConflictException("The section has reached its maximum capacity.");
            }

            Enrollment enrollment = dto.ToEntity();
            enrollment.Status = EnrollmentStatus.Active;

            _unitOfWork.Enrollments.Add(enrollment);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return enrollment.ToDto();
        }

        public async Task<EnrollmentDto> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            Enrollment? enrollment = await _unitOfWork.Enrollments.GetByIdAsync(id, cancellationToken);

            if (enrollment == null)
            {
                throw new NotFoundException($"Enrollment with ID {id} was not found.");
            }

            return enrollment.ToDto();
        }

        public async Task<PagedResult<EnrollmentDto>> GetPagedAsync(EnrollmentQueryParameters parameters, CancellationToken cancellationToken = default)
        {
            PagedResult<Enrollment> result = await _unitOfWork.Enrollments.GetPagedAsync(parameters, cancellationToken);

            List<EnrollmentDto> enrollments = result.Items.Select(enrollment => enrollment.ToDto()).ToList();

            return PagedResult<EnrollmentDto>.Create(enrollments, result.TotalCount, parameters.PageNumber, parameters.PageSize);
        }

        public async Task<EnrollmentDto> CalculateFinalResultAsync(int id, CancellationToken cancellationToken = default)
        {
            Enrollment? enrollment = await _unitOfWork.Enrollments.GetByIdAsync(id, cancellationToken);

            if (enrollment == null)
            {
                throw new NotFoundException("Enrollment not found.");
            }

            if (enrollment.Status != EnrollmentStatus.Active)
            {
                throw new ConflictException("Final result can only be calculated for active enrollments.");
            }

            decimal finalAverage = await CalculateFinalAverageAsync(enrollment, cancellationToken);

            enrollment.FinalAverage = finalAverage;
            enrollment.ResultStatus = finalAverage >= 50 ? ResultStatus.Passed : ResultStatus.Failed;

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return enrollment.ToDto();
        }

        // TODO: Initially, until we add authentication & authorization, employee identity is passed as input.
        public async Task<EnrollmentDto> ApproveFinalResultAsync(int id, int approvedByEmployeeId, CancellationToken cancellationToken = default)
        {
            Enrollment? enrollment = await _unitOfWork.Enrollments.GetByIdAsync(id, cancellationToken);

            if (enrollment == null)
            {
                throw new NotFoundException("Enrollment not found.");
            }

            if (enrollment.Status != EnrollmentStatus.Active)
            {
                throw new ConflictException("Only active enrollments can have their final results approved.");
            }

            if (!enrollment.FinalAverage.HasValue || !enrollment.ResultStatus.HasValue)
            {
                throw new ConflictException("The final result must be calculated before it can be approved.");
            }

            decimal currentAverage = await CalculateFinalAverageAsync(enrollment, cancellationToken);
            ResultStatus currentResultStatus = currentAverage >= 50 ? ResultStatus.Passed : ResultStatus.Failed;

            if (enrollment.FinalAverage.Value != currentAverage || enrollment.ResultStatus.Value != currentResultStatus)
            {
                throw new ConflictException("Grades have changed since the final result was calculated. Recalculate the result before approval.");
            }

            enrollment.ApprovedByEmployeeId = approvedByEmployeeId;
            enrollment.ApprovedAt = DateTime.UtcNow;
            enrollment.Status = EnrollmentStatus.Completed;

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return enrollment.ToDto();
        }

        public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            Enrollment? enrollment = await _unitOfWork.Enrollments.GetByIdAsync(id, cancellationToken);

            if (enrollment == null)
            {
                throw new NotFoundException($"Enrollment with ID {id} was not found.");
            }

            bool hasRelatedRecords = await _unitOfWork.Enrollments.HasAttendanceGradesOrInstallmentsAsync(id, cancellationToken);

            if (hasRelatedRecords)
            {
                throw new ConflictException("Cannot delete an enrollment that has attendance, grades, or installments.");
            }

            _unitOfWork.Enrollments.Delete(enrollment);

            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        private async Task<decimal> CalculateFinalAverageAsync(Enrollment enrollment, CancellationToken cancellationToken)
        {
            List<ClassSubject> classSubjects = await _unitOfWork.Enrollments.GetClassSubjectsForResultAsync(enrollment.SectionId, enrollment.Id, cancellationToken);

            if (classSubjects.Count == 0)
            {
                throw new ConflictException("No subjects are assigned to this section.");
            }

            decimal totalResults = 0;

            foreach (ClassSubject classSubject in classSubjects)
            {
                if (classSubject.Assessments.Count == 0)
                {
                    throw new ConflictException($"No assessments are defined for ClassSubject {classSubject.Id}.");
                }

                decimal totalWeight = classSubject.Assessments.Sum(a => a.Weight);

                if (totalWeight != 100)
                {
                    throw new ConflictException($"The total assessment weight for ClassSubject {classSubject.Id} must equal 100 before calculating the final result.");
                }

                decimal subjectResult = 0;

                foreach (Assessment assessment in classSubject.Assessments)
                {
                    if (assessment.MaxScore <= 0)
                    {
                        throw new ConflictException($"Assessment {assessment.Id} has an invalid maximum score.");
                    }

                    Grade? grade = assessment.Grades.FirstOrDefault();
                    decimal score = grade?.Score ?? 0;

                    subjectResult += (score / assessment.MaxScore) * assessment.Weight;
                }

                totalResults += subjectResult;
            }

            return Math.Round(totalResults / classSubjects.Count, 2, MidpointRounding.AwayFromZero);
        }
    }
}
