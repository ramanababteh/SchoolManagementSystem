using Core.Common.Pagination;
using Core.DTOs.ClassSubjects;
using Core.Interfaces.Repositories;
using Core.Models;
using DataAccess.Context;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repositories
{
    public class ClassSubjectRepository : IClassSubjectRepository
    {
        private readonly SchoolDbContext _context;

        public ClassSubjectRepository(SchoolDbContext context)
        {
            _context = context;
        }

        public void Add(ClassSubject classSubject)
        {
            _context.ClassSubjects.Add(classSubject);
        }

        public async Task<ClassSubject?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            return await _context.ClassSubjects.FindAsync(new object?[] { id }, cancellationToken);
        }

        public async Task<bool> ExistsAsync(int subjectId, int sectionId, int semesterId, int? excludedId = null, CancellationToken cancellationToken = default)
        {
            return await _context.ClassSubjects.AnyAsync(
                cs => cs.SubjectId == subjectId &&
                      cs.SectionId == sectionId &&
                      cs.SemesterId == semesterId &&
                      (!excludedId.HasValue || cs.Id != excludedId.Value),
                cancellationToken);
        }

        public async Task<bool> HasAssessmentsAsync(int classSubjectId, CancellationToken cancellationToken = default)
        {
            return await _context.Assessments.AnyAsync(a => a.ClassSubjectId == classSubjectId, cancellationToken);
        }

        public void Delete(ClassSubject classSubject)
        {
            _context.ClassSubjects.Remove(classSubject);
        }

        public async Task<PagedResult<ClassSubject>> GetPagedAsync(ClassSubjectQueryParameters parameters, CancellationToken cancellationToken = default)
        {
            IQueryable<ClassSubject> query = _context.ClassSubjects.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(parameters.SearchTerm))
            {
                query = query.Where(cs => cs.Subject.Name.Contains(parameters.SearchTerm) || cs.Section.Name.Contains(parameters.SearchTerm));
            }

            if (parameters.SubjectId.HasValue)
            {
                query = query.Where(cs => cs.SubjectId == parameters.SubjectId.Value);
            }

            if (parameters.SectionId.HasValue)
            {
                query = query.Where(cs => cs.SectionId == parameters.SectionId.Value);
            }

            if (parameters.SemesterId.HasValue)
            {
                query = query.Where(cs => cs.SemesterId == parameters.SemesterId.Value);
            }

            if (parameters.EmployeeId.HasValue)
            {
                query = query.Where(cs => cs.EmployeeId == parameters.EmployeeId.Value);
            }

            if (parameters.SortDescending)
            {
                query = query.OrderByDescending(cs => cs.Subject.Name).ThenBy(cs => cs.Id);
            }
            else
            {
                query = query.OrderBy(cs => cs.Subject.Name).ThenBy(cs => cs.Id);
            }

            int totalCount = await query.CountAsync(cancellationToken);

            List<ClassSubject> classSubjects = await query
                .Skip((parameters.PageNumber - 1) * parameters.PageSize)
                .Take(parameters.PageSize)
                .ToListAsync(cancellationToken);

            return PagedResult<ClassSubject>.Create(
                classSubjects,
                totalCount,
                parameters.PageNumber, 
                parameters.PageSize);
        }
    }
}
