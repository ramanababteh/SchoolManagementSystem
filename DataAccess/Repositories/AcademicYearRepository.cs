using Core.Common.Pagination;
using Core.DTOs.AcademicYears;
using Core.Interfaces.Repositories;
using Core.Models;
using DataAccess.Context;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repositories
{
    public class AcademicYearRepository : IAcademicYearRepository
    {
        private readonly SchoolDbContext _context;

        public AcademicYearRepository(SchoolDbContext context)
        {
            _context = context;
        }

        public void Add(AcademicYear academicYear)
        {
            _context.AcademicYears.Add(academicYear);
        }

        public async Task<AcademicYear?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            return await _context.AcademicYears.FindAsync(new object?[] { id }, cancellationToken);
        }

        public async Task<bool> ExistsByNameAsync(string name, CancellationToken cancellationToken = default)
        {
            return await _context.AcademicYears.AnyAsync(ay => ay.Name == name, cancellationToken);
        }

        public async Task<bool> HasSemestersOrSectionsAsync(int academicYearId, CancellationToken cancellationToken = default)
        {
            bool hasSemesters = await _context.Semesters.AnyAsync(s => s.AcademicYearId == academicYearId, cancellationToken);

            if (hasSemesters) { return true; }

            return await _context.Sections.AnyAsync(s => s.AcademicYearId == academicYearId, cancellationToken);
        }

        public void Delete(AcademicYear academicYear)
        {
            _context.AcademicYears.Remove(academicYear);
        }

        public async Task<PagedResult<AcademicYear>> GetPagedAsync(AcademicYearQueryParameters parameters, CancellationToken cancellationToken = default)
        {
            IQueryable<AcademicYear> query = _context.AcademicYears.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(parameters.SearchTerm))
            {
                string searchTerm = parameters.SearchTerm.Trim();

                query = query.Where(ay => ay.Name.Contains(searchTerm));
            }

            if (parameters.Status.HasValue)
            {
                query = query.Where(ay => ay.Status == parameters.Status.Value);
            }

            if (parameters.SortDescending)
            {
                query = query.OrderByDescending(ay => ay.Name).ThenBy(ay => ay.Id);
            }
            else
            {
                query = query.OrderBy(ay => ay.Name).ThenBy(ay => ay.Id);
            }

            int totalCount = await query.CountAsync(cancellationToken);

            List<AcademicYear> academicYears = await query
                .Skip((parameters.PageNumber - 1) * parameters.PageSize)
                .Take(parameters.PageSize)
                .ToListAsync(cancellationToken);

            return PagedResult<AcademicYear>.Create(
                academicYears,
                totalCount,
                parameters.PageNumber,
                parameters.PageSize);
        }
    }
}
