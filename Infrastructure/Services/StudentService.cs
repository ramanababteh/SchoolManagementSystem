using Core.Common.Exceptions;
using Core.Common.Pagination;
using Core.DTOs.Students;
using Core.Enums;
using Core.Interfaces.Repositories;
using Core.Interfaces.Services;
using Core.Models;
using Infrastructure.Mapping;

namespace Infrastructure.Services
{
    public class StudentService : IStudentService
    {
        private readonly IUnitOfWork _unitOfWork;

        public StudentService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<StudentDto> CreateAsync(CreateStudentDto dto, CancellationToken cancellationToken = default)
        {
            Guardian? guardian = await _unitOfWork.Guardians.GetByIdAsync(dto.GuardianId, cancellationToken);

            if (guardian == null)
            {
                throw new NotFoundException($"Guardian with ID {dto.GuardianId} was not found.");
            }

            bool exists = await _unitOfWork.Students.ExistsByNationalIdAsync(dto.NationalId, cancellationToken);

            if (exists)
            {
                throw new ConflictException("A student with this National ID already exists.");
            }

            Student student = dto.ToEntity();
            student.Status = StudentStatus.Active;

            _unitOfWork.Students.Add(student);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return student.ToDto();
        }

        public async Task<StudentDto> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            Student? student = await _unitOfWork.Students.GetByIdAsync(id, cancellationToken);

            if (student == null)
            {
                throw new NotFoundException($"Student with ID {id} was not found.");
            }

            return student.ToDto();
        }

        public async Task<PagedResult<StudentDto>> GetPagedAsync(StudentQueryParameters parameters, CancellationToken cancellationToken = default)
        {
            PagedResult<Student> result = await _unitOfWork.Students.GetPagedAsync(parameters, cancellationToken);

            List<StudentDto> students = result.Items.Select(student => student.ToDto()).ToList();

            return PagedResult<StudentDto>.Create(students, result.TotalCount, parameters.PageNumber, parameters.PageSize);
        }

        public async Task<StudentDto> UpdateAsync(int id, UpdateStudentDto dto, CancellationToken cancellationToken = default)
        {
            Student? student = await _unitOfWork.Students.GetByIdAsync(id, cancellationToken);

            if (student == null)
            {
                throw new NotFoundException($"Student with ID {id} was not found.");
            }

            if (student.GuardianId != dto.GuardianId)
            {
                Guardian? guardian = await _unitOfWork.Guardians.GetByIdAsync(dto.GuardianId, cancellationToken);

                if (guardian == null)
                {
                    throw new NotFoundException($"Guardian with ID {dto.GuardianId} was not found.");
                }
            }

            student.UpdateEntity(dto);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return student.ToDto();
        }

        public async Task UpdateStatusAsync(int id, UpdateStudentStatusDto dto, CancellationToken cancellationToken = default)
        {
            Student? student = await _unitOfWork.Students.GetByIdAsync(id, cancellationToken);

            if (student == null)
            {
                throw new NotFoundException($"Student with ID {id} was not found.");
            }

            List<Enrollment> activeEnrollments = await _unitOfWork.Students.GetActiveEnrollmentsAsync(id, cancellationToken);

            if (dto.Status == StudentStatus.Graduated && activeEnrollments.Count > 0)
            {
                throw new ConflictException("Cannot graduate a student with active enrollments.");
            }

            if (dto.Status == StudentStatus.Withdrawn)
            {
                foreach (Enrollment enrollment in activeEnrollments)
                {
                    enrollment.Status = EnrollmentStatus.Withdrawn;
                }
            }

            student.Status = dto.Status;

            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            Student? student = await _unitOfWork.Students.GetByIdAsync(id, cancellationToken);

            if (student == null)
            {
                throw new NotFoundException($"Student with ID {id} was not found.");
            }

            bool hasEnrollments = await _unitOfWork.Students.HasEnrollmentsAsync(id, cancellationToken);

            if (hasEnrollments)
            {
                throw new ConflictException("Cannot delete a student who has associated enrollments.");
            }

            _unitOfWork.Students.Delete(student);

            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}
