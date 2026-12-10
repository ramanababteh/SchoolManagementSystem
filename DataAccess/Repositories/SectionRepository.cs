using Core.Common.Pagination;
using Core.DTOs.Sections;
using Core.Enums;
using Core.Interfaces.Repositories;
using Core.Models;
using DataAccess.Context;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repositories
{
    public class SectionRepository : ISectionRepository
    {
        private readonly SchoolDbContext _context;

        public SectionRepository(SchoolDbContext context)
        {
            _context = context;
        }

        public void Add(Section section)
        {
            _context.Sections.Add(section);
        }

        public async Task<Section?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            return await _context.Sections.FindAsync(new object?[] { id }, cancellationToken);
        }

        public async Task<bool> ExistsAsync(int academicYearId, int gradeLevel, string name, int? excludedSectionId = null, CancellationToken cancellationToken = default)
        {
            return await _context.Sections.AnyAsync(
                s => s.AcademicYearId == academicYearId &&
                     s.GradeLevel == gradeLevel &&
                     s.Name == name &&
                     (!excludedSectionId.HasValue || s.Id != excludedSectionId.Value),
                cancellationToken);
        }

        public async Task<bool> HasEnrollmentsOrClassSubjectsAsync(int sectionId, CancellationToken cancellationToken = default)
        {
            return await _context.Sections.AnyAsync(s => s.Id == sectionId && (s.Enrollments.Any() || s.ClassSubjects.Any()), cancellationToken);
        }

        public async Task<int> GetActiveEnrollmentCountAsync(int sectionId, CancellationToken cancellationToken = default)
        {
            return await _context.Enrollments.CountAsync(e => e.SectionId == sectionId && e.Status == EnrollmentStatus.Active, cancellationToken);
        }

        public void Delete(Section section)
        {
            _context.Sections.Remove(section);
        }

        public async Task<PagedResult<Section>> GetPagedAsync(SectionQueryParameters parameters, CancellationToken cancellationToken = default)
        {
            IQueryable<Section> query = _context.Sections.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(parameters.SearchTerm))
            {
                query = query.Where(s => s.Name.Contains(parameters.SearchTerm) || s.Hall.Contains(parameters.SearchTerm));
            }

            if (parameters.AcademicYearId.HasValue)
            {
                query = query.Where(s => s.AcademicYearId == parameters.AcademicYearId.Value);
            }

            if (parameters.GradeLevel.HasValue)
            {
                query = query.Where(s => s.GradeLevel == parameters.GradeLevel.Value);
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

            List<Section> sections = await query
                .Skip((parameters.PageNumber - 1) * parameters.PageSize)
                .Take(parameters.PageSize)
                .ToListAsync(cancellationToken);

            return PagedResult<Section>.Create(
                sections,
                totalCount,
                parameters.PageNumber, 
                parameters.PageSize);
        }
    }
}
