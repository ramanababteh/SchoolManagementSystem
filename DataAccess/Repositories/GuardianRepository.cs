using Core.Common.Pagination;
using Core.Interfaces.Repositories;
using Core.Models;
using DataAccess.Context;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repositories
{
    public class GuardianRepository : IGuardianRepository
    {
        private readonly SchoolDbContext _context;

        public GuardianRepository(SchoolDbContext context)
        {
            _context = context;
        }

        public void Add(Guardian guardian)
        {
            _context.Guardians.Add(guardian);
        }

        public async Task<Guardian?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            return await _context.Guardians.FindAsync(new object?[] { id }, cancellationToken);
        }

        public async Task<bool> ExistsByNationalIdAsync(string nationalId, CancellationToken cancellationToken = default)
        {
            return await _context.Guardians.AnyAsync(g => g.NationalId == nationalId, cancellationToken);
        }

        public async Task<bool> HasStudentsAsync(int guardianId, CancellationToken cancellationToken = default)
        {
            return await _context.Students.AnyAsync(s => s.GuardianId == guardianId, cancellationToken);
        }

        public void Delete(Guardian guardian)
        {
            _context.Guardians.Remove(guardian);
        }

        public async Task<PagedResult<Guardian>> GetPagedAsync(PaginationParameters parameters, CancellationToken cancellationToken = default)
        {
            IQueryable<Guardian> query = _context.Guardians.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(parameters.SearchTerm))
            {
                string searchTerm = parameters.SearchTerm.Trim();

                query = query.Where(g => g.FirstName.Contains(searchTerm) || g.LastName.Contains(searchTerm) || g.NationalId.Contains(searchTerm) || g.PhoneNumber.Contains(searchTerm));
            }

            if (parameters.SortDescending)
            {
                query = query.OrderByDescending(g => g.FirstName).ThenByDescending(g => g.LastName).ThenBy(g => g.Id);
            }
            else
            {
                query = query.OrderBy(g => g.FirstName).ThenBy(g => g.LastName).ThenBy(g => g.Id);
            }

            int totalCount = await query.CountAsync(cancellationToken);

            List<Guardian> guardians = await query
                .Skip((parameters.PageNumber - 1) * parameters.PageSize)
                .Take(parameters.PageSize)
                .ToListAsync(cancellationToken);

            return PagedResult<Guardian>.Create(
                guardians,
                totalCount,
                parameters.PageNumber,
                parameters.PageSize);
        }
    }
}
