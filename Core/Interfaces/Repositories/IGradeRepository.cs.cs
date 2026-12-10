using Core.Common.Pagination;
using Core.DTOs.Grades;
using Core.Models;

namespace Core.Interfaces.Repositories
{
    public interface IGradeRepository
    {
        void Add(Grade grade);

        Task<Grade?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

        Task<bool> ExistsAsync(int assessmentId, int enrollmentId, CancellationToken cancellationToken = default);

        Task<PagedResult<Grade>> GetPagedAsync(GradeQueryParameters parameters, CancellationToken cancellationToken = default);
    }
}
