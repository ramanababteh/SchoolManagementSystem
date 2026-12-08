using Core.Common.Pagination;
using Core.Models;

namespace Core.Interfaces.Repositories
{
    public interface IGuardianRepository
    {
        void Add(Guardian guardian);

        Task<Guardian?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

        Task<bool> ExistsByNationalIdAsync(string nationalId, CancellationToken cancellationToken = default);

        Task<bool> HasStudentsAsync(int guardianId, CancellationToken cancellationToken = default);

        void Delete(Guardian guardian);

        Task<PagedResult<Guardian>> GetPagedAsync(PaginationParameters parameters, CancellationToken cancellationToken = default);
    }
}
