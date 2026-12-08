using Core.Common.Pagination;
using Core.Interfaces.Repositories;
using Core.Models;
using DataAccess.Context;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repositories
{
    public class SubjectRepository : ISubjectRepository
    {
        private readonly SchoolDbContext _context;

        public SubjectRepository(SchoolDbContext context)
        {
            _context = context;
        }

        public void Add(Subject subject)
        {
            _context.Subjects.Add(subject);
        }

        public async Task<Subject?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            return await _context.Subjects.FindAsync(new object?[] { id }, cancellationToken);
        }

        public async Task<bool> ExistsByCodeAsync(string code, CancellationToken cancellationToken = default)
        {
            return await _context.Subjects.AnyAsync(s => s.Code == code, cancellationToken);
        }

        public async Task<bool> HasClassSubjectsAsync(int subjectId, CancellationToken cancellationToken = default)
        {
            return await _context.ClassSubjects.AnyAsync(cs => cs.SubjectId == subjectId, cancellationToken);
        }

        public void Delete(Subject subject)
        {
            _context.Subjects.Remove(subject);
        }

        public async Task<PagedResult<Subject>> GetPagedAsync(PaginationParameters parameters, CancellationToken cancellationToken = default)
        {
            IQueryable<Subject> query = _context.Subjects.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(parameters.SearchTerm))
            {
                query = query.Where(s => s.Name.Contains(parameters.SearchTerm) || s.Code.Contains(parameters.SearchTerm));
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

            List<Subject> subjects = await query
                .Skip((parameters.PageNumber - 1) * parameters.PageSize)
                .Take(parameters.PageSize)
                .ToListAsync(cancellationToken);

            return PagedResult<Subject>.Create(
                subjects, 
                parameters.PageNumber, 
                parameters.PageSize, 
                totalCount);
        }
    }
}
