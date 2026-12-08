using Core.Common.Pagination;
using Core.Models;

namespace Core.Interfaces.Repositories
{
    public interface ISubjectRepository
    {
        void Add(Subject subject);

        Task<Subject?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

        Task<bool> ExistsByCodeAsync(string code, CancellationToken cancellationToken = default);

        Task<bool> HasClassSubjectsAsync(int subjectId, CancellationToken cancellationToken = default);

        void Delete(Subject subject);

        Task<PagedResult<Subject>> GetPagedAsync(PaginationParameters parameters, CancellationToken cancellationToken = default);
    }
}
