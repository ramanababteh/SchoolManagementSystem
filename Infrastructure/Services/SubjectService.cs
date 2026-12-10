using Core.Common.Exceptions;
using Core.Common.Pagination;
using Core.DTOs.Subjects;
using Core.Interfaces.Repositories;
using Core.Interfaces.Services;
using Core.Models;
using Infrastructure.Mapping;

namespace Infrastructure.Services
{
    public class SubjectService : ISubjectService
    {
        private readonly IUnitOfWork _unitOfWork;

        public SubjectService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<SubjectDto> CreateAsync(CreateSubjectDto dto, CancellationToken cancellationToken = default)
        {
            bool subjectExists = await _unitOfWork.Subjects.ExistsByCodeAsync(dto.Code, cancellationToken);

            if (subjectExists)
            {
                throw new ConflictException("A subject with the same code already exists.");
            }

            Subject subject = dto.ToEntity();

            _unitOfWork.Subjects.Add(subject);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return subject.ToDto();
        }

        public async Task<SubjectDto> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            Subject? subject = await _unitOfWork.Subjects.GetByIdAsync(id, cancellationToken);

            if (subject == null)
            {
                throw new NotFoundException($"Subject with ID {id} was not found.");
            }

            return subject.ToDto();
        }

        public async Task<PagedResult<SubjectDto>> GetPagedAsync(PaginationParameters parameters, CancellationToken cancellationToken = default)
        {
            PagedResult<Subject> result = await _unitOfWork.Subjects.GetPagedAsync(parameters, cancellationToken);

            List<SubjectDto> subjects = result.Items.Select(subject => subject.ToDto()).ToList();

            return PagedResult<SubjectDto>.Create(subjects, result.TotalCount, parameters.PageNumber, parameters.PageSize);
        }

        public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            Subject? subject = await _unitOfWork.Subjects.GetByIdAsync(id, cancellationToken);

            if (subject == null)
            {
                throw new NotFoundException($"Subject with ID {id} was not found.");
            }

            bool hasClassSubjects = await _unitOfWork.Subjects.HasClassSubjectsAsync(id, cancellationToken);

            if (hasClassSubjects)
            {
                throw new ConflictException("Cannot delete a subject that has associated class subjects.");
            }

            _unitOfWork.Subjects.Delete(subject);

            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}
