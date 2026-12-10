using Core.Common.Pagination;
using Core.DTOs.Enrollments;
using Core.Interfaces.Repositories;
using Core.Models;
using DataAccess.Context;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repositories
{
    public class EnrollmentRepository : IEnrollmentRepository
    {
        private readonly SchoolDbContext _context;

        public EnrollmentRepository(SchoolDbContext context)
        {
            _context = context;
        }

        public void Add(Enrollment enrollment)
        {
            _context.Enrollments.Add(enrollment);
        }

        public async Task<Enrollment?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            return await _context.Enrollments.FindAsync(new object?[] { id }, cancellationToken);
        }

        public async Task<bool> ExistsAsync(int studentId, int sectionId, CancellationToken cancellationToken = default)
        {
            return await _context.Enrollments.AnyAsync(e => e.StudentId == studentId && e.SectionId == sectionId, cancellationToken);
        }

        public async Task<List<ClassSubject>> GetClassSubjectsForResultAsync(int sectionId, int enrollmentId, CancellationToken cancellationToken = default)
        {
            return await _context.ClassSubjects.AsNoTracking().Where(cs => cs.SectionId == sectionId).Include(cs => cs.Assessments).ThenInclude(a => a.Grades.Where(g => g.EnrollmentId == enrollmentId)).ToListAsync(cancellationToken);
        }

        public async Task<bool> HasAttendanceGradesOrInstallmentsAsync(int enrollmentId, CancellationToken cancellationToken = default)
        {
            return await _context.Enrollments.AnyAsync(e => e.Id == enrollmentId && (e.Attendances.Any() || e.Grades.Any() || e.Installments.Any()), cancellationToken);
        }

        public void Delete(Enrollment enrollment)
        {
            _context.Enrollments.Remove(enrollment);
        }

        public async Task<PagedResult<Enrollment>> GetPagedAsync(EnrollmentQueryParameters parameters, CancellationToken cancellationToken = default)
        {
            IQueryable<Enrollment> query = _context.Enrollments.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(parameters.SearchTerm))
            {
                query = query.Where(e => e.Student.FirstName.Contains(parameters.SearchTerm) || e.Student.LastName.Contains(parameters.SearchTerm) || e.Student.NationalId.Contains(parameters.SearchTerm));
            }

            if (parameters.StudentId.HasValue)
            {
                query = query.Where(e => e.StudentId == parameters.StudentId.Value);
            }

            if (parameters.SectionId.HasValue)
            {
                query = query.Where(e => e.SectionId == parameters.SectionId.Value);
            }

            if (parameters.AcademicYearId.HasValue)
            {
                query = query.Where(e => e.Section.AcademicYearId == parameters.AcademicYearId.Value);
            }

            if (parameters.Status.HasValue)
            {
                query = query.Where(e => e.Status == parameters.Status.Value);
            }

            if (parameters.SortDescending)
            {
                query = query.OrderBy(e => e.FinalAverage == null).ThenByDescending(e => e.FinalAverage).ThenBy(e => e.Id);
            }
            else
            {
                query = query.OrderBy(e => e.FinalAverage == null).ThenBy(e => e.FinalAverage).ThenBy(e => e.Id);
            }

            int totalCount = await query.CountAsync(cancellationToken);

            List<Enrollment> enrollments = await query
                .Skip((parameters.PageNumber - 1) * parameters.PageSize)
                .Take(parameters.PageSize)
                .ToListAsync(cancellationToken);

            return PagedResult<Enrollment>.Create(
                enrollments,
                totalCount,
                parameters.PageNumber, 
                parameters.PageSize);
        }
    }
}
