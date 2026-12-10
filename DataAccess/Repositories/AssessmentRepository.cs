using Core.Common.Pagination;
using Core.DTOs.Assessments;
using Core.Interfaces.Repositories;
using Core.Models;
using DataAccess.Context;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repositories
{
    public class AssessmentRepository : IAssessmentRepository
    {
        private readonly SchoolDbContext _context;

        public AssessmentRepository(SchoolDbContext context)
        {
            _context = context;
        }

        public void Add(Assessment assessment)
        {
            _context.Assessments.Add(assessment);
        }

        public async Task<Assessment?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            return await _context.Assessments.FindAsync(new object?[] { id }, cancellationToken);
        }


        public async Task<decimal> GetTotalWeightAsync(int classSubjectId, int? excludedAssessmentId = null, CancellationToken cancellationToken = default)
        {
            IQueryable<Assessment> query = _context.Assessments.Where(a => a.ClassSubjectId == classSubjectId);

            if (excludedAssessmentId.HasValue)
            {
                query = query.Where(a => a.Id != excludedAssessmentId.Value);
            }

            return await query.SumAsync(a => (decimal?)a.Weight, cancellationToken) ?? 0;
        }

        public async Task<bool> HasGradesAboveScoreAsync(int assessmentId, decimal maxScore, CancellationToken cancellationToken = default)
        {
            return await _context.Grades.AnyAsync(g => g.AssessmentId == assessmentId && g.Score > maxScore,cancellationToken);
        }


        public async Task<bool> HasGradesAsync(int assessmentId, CancellationToken cancellationToken = default)
        {
            return await _context.Grades.AnyAsync(g => g.AssessmentId == assessmentId, cancellationToken);
        }

        public void Delete(Assessment assessment)
        {
            _context.Assessments.Remove(assessment);
        }

        public async Task<PagedResult<Assessment>> GetPagedAsync(AssessmentQueryParameters parameters, CancellationToken cancellationToken = default)
        {
            IQueryable<Assessment> query = _context.Assessments.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(parameters.SearchTerm))
            {
                query = query.Where(a => a.Title.Contains(parameters.SearchTerm));
            }

            if (parameters.ClassSubjectId.HasValue)
            {
                query = query.Where(a => a.ClassSubjectId == parameters.ClassSubjectId.Value);
            }

            if (parameters.Type.HasValue)
            {
                query = query.Where(a => a.Type == parameters.Type.Value);
            }

            if (parameters.SortDescending)
            {
                query = query.OrderByDescending(a => a.AssessmentDate).ThenBy(a => a.Id);
            }
            else
            {
                query = query.OrderBy(a => a.AssessmentDate).ThenBy(a => a.Id);
            }

            int totalCount = await query.CountAsync(cancellationToken);

            List<Assessment> assessments = await query
                .Skip((parameters.PageNumber - 1) * parameters.PageSize)
                .Take(parameters.PageSize)
                .ToListAsync(cancellationToken);

            return PagedResult<Assessment>.Create(
                assessments,
                totalCount,
                parameters.PageNumber, 
                parameters.PageSize);
        }
    }
}
