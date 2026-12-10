using Core.Common.Pagination;
using Core.DTOs.Semesters;
using Core.Interfaces.Repositories;
using Core.Models;
using DataAccess.Context;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repositories
{
    public class SemesterRepository : ISemesterRepository
    {
        private readonly SchoolDbContext _context;

        public SemesterRepository(SchoolDbContext context)
        {
            _context = context;
        }

        public void Add(Semester semester)
        {
            _context.Semesters.Add(semester);
        }

        public async Task<Semester?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            return await _context.Semesters.FindAsync(new object?[] { id }, cancellationToken);
        }

        public async Task<List<Semester>> GetByAcademicYearIdAsync(int academicYearId, CancellationToken cancellationToken = default)
        {
            return await _context.Semesters.Where(s => s.AcademicYearId == academicYearId).ToListAsync(cancellationToken);
        }

        public async Task<bool> HasClassSubjectsAsync(int semesterId, CancellationToken cancellationToken = default)
        {
            return await _context.ClassSubjects.AnyAsync(cs => cs.SemesterId == semesterId, cancellationToken);
        }

        public void Delete(Semester semester)
        {
            _context.Semesters.Remove(semester);
        }

        public async Task<PagedResult<Semester>> GetPagedAsync(SemesterQueryParameters parameters, CancellationToken cancellationToken = default)
        {
            IQueryable<Semester> query = _context.Semesters.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(parameters.SearchTerm))
            {
                string searchTerm = parameters.SearchTerm.Trim();

                query = query.Where(s => s.Name.Contains(searchTerm));
            }

            if (parameters.AcademicYearId.HasValue)
            {
                query = query.Where(s => s.AcademicYearId == parameters.AcademicYearId.Value);
            }

            if (parameters.Status.HasValue)
            {
                query = query.Where(s => s.Status == parameters.Status.Value);
            }

            if (parameters.SortDescending)
            {
                query = query.OrderByDescending(s => s.Name).ThenBy(s => s.Id);
            }
            else
            {
                query = query.OrderBy(s => s.Name).ThenBy(s => s.Id);
            }

            int totalCount = await query.CountAsync(cancellationToken);

            List<Semester> semesters = await query
                .Skip((parameters.PageNumber - 1) * parameters.PageSize)
                .Take(parameters.PageSize)
                .ToListAsync(cancellationToken);

            return PagedResult<Semester>.Create(
                semesters,
                totalCount,
                parameters.PageNumber,
                parameters.PageSize);
        }
    }
}
