using Core.Common;
using Core.DTOs.ClassSubjects;
using Core.Models;

namespace Core.Interfaces.Repositories
{
    public interface IClassSubjectRepository
    {
        void Add(ClassSubject classSubject);

        Task<ClassSubject?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

        Task<bool> HasAssessmentsAsync(int classSubjectId, CancellationToken cancellationToken = default);

        void Delete(ClassSubject classSubject);

        Task<PagedResult<ClassSubject>> GetPagedAsync(ClassSubjectQueryParameters parameters, CancellationToken cancellationToken = default);
    }
}
