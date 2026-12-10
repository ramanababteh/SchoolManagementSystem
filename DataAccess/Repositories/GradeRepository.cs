using Core.Common.Pagination;
using Core.DTOs.Grades;
using Core.Interfaces.Repositories;
using Core.Models;
using DataAccess.Context;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repositories
{
    public class GradeRepository : IGradeRepository
    {
        private readonly SchoolDbContext _context;

        public GradeRepository(SchoolDbContext context)
        {
            _context = context;
        }

        public void Add(Grade grade)
        {
            _context.Grades.Add(grade);
        }

        public async Task<Grade?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            return await _context.Grades.FindAsync(new object?[] { id }, cancellationToken);
        }


        public async Task<bool> ExistsAsync(int assessmentId, int enrollmentId, CancellationToken cancellationToken = default)
        {
            return await _context.Grades.AnyAsync(g => g.AssessmentId == assessmentId && g.EnrollmentId == enrollmentId, cancellationToken);
        }


        public async Task<PagedResult<Grade>> GetPagedAsync(GradeQueryParameters parameters, CancellationToken cancellationToken = default)
        {
            IQueryable<Grade> query = _context.Grades.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(parameters.SearchTerm))
            {
                query = query.Where(g => g.Enrollment.Student.FirstName.Contains(parameters.SearchTerm) || g.Enrollment.Student.LastName.Contains(parameters.SearchTerm) || g.Enrollment.Student.NationalId.Contains(parameters.SearchTerm));
            }

            if (parameters.AssessmentId.HasValue)
            {
                query = query.Where(g => g.AssessmentId == parameters.AssessmentId.Value);
            }

            if (parameters.EnrollmentId.HasValue)
            {
                query = query.Where(g => g.EnrollmentId == parameters.EnrollmentId.Value);
            }

            if (parameters.SortDescending)
            {
                query = query.OrderByDescending(g => g.Score).ThenBy(g => g.Id);
            }
            else
            {
                query = query.OrderBy(g => g.Score).ThenBy(g => g.Id);
            }

            int totalCount = await query.CountAsync(cancellationToken);

            List<Grade> grades = await query
                .Skip((parameters.PageNumber - 1) * parameters.PageSize)
                .Take(parameters.PageSize)
                .ToListAsync(cancellationToken);

            return PagedResult<Grade>.Create(
                grades,
                totalCount,
                parameters.PageNumber, 
                parameters.PageSize);
        }
    }
}
