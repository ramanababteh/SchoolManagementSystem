using Core.Common.Pagination;
using Core.DTOs.Students;
using Core.Enums;
using Core.Interfaces.Repositories;
using Core.Models;
using DataAccess.Context;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repositories
{
    public class StudentRepository : IStudentRepository
    {
        private readonly SchoolDbContext _context;

        public StudentRepository(SchoolDbContext context)
        {
            _context = context;
        }

        public void Add(Student student)
        {
            _context.Students.Add(student);
        }

        public async Task<Student?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            return await _context.Students.FindAsync(new object?[] { id }, cancellationToken);
        }

        public async Task<bool> ExistsByNationalIdAsync(string nationalId, CancellationToken cancellationToken = default)
        {
            return await _context.Students.AnyAsync(s => s.NationalId == nationalId, cancellationToken);
        }

        public async Task<bool> HasEnrollmentsAsync(int studentId, CancellationToken cancellationToken = default)
        {
            return await _context.Enrollments.AnyAsync(e => e.StudentId == studentId, cancellationToken);
        }

        public async Task<List<Enrollment>> GetActiveEnrollmentsAsync(int studentId, CancellationToken cancellationToken = default)
        {
            return await _context.Enrollments.Where(e => e.StudentId == studentId && e.Status == EnrollmentStatus.Active).ToListAsync(cancellationToken);
        }

        public void Delete(Student student)
        {
            _context.Students.Remove(student);
        }

        public async Task<PagedResult<Student>> GetPagedAsync(StudentQueryParameters parameters, CancellationToken cancellationToken = default)
        {
            IQueryable<Student> query = _context.Students.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(parameters.SearchTerm))
            {
                string searchTerm = parameters.SearchTerm.Trim();

                query = query.Where(s => s.FirstName.Contains(searchTerm) || s.LastName.Contains(searchTerm) || s.NationalId.Contains(searchTerm));
            }

            if (parameters.Status.HasValue)
            {
                query = query.Where(s => s.Status == parameters.Status.Value);
            }

            if (parameters.GuardianId.HasValue)
            {
                query = query.Where(s => s.GuardianId == parameters.GuardianId.Value);
            }

            if (parameters.SortDescending)
            {
                query = query.OrderByDescending(s => s.FirstName).ThenByDescending(s => s.LastName).ThenBy(s => s.Id);
            }
            else
            {
                query = query.OrderBy(s => s.FirstName).ThenBy(s => s.LastName).ThenBy(s => s.Id);
            }

            int totalCount = await query.CountAsync(cancellationToken);

            List<Student> students = await query
                .Skip((parameters.PageNumber - 1) * parameters.PageSize)
                .Take(parameters.PageSize)
                .ToListAsync(cancellationToken);

            return PagedResult<Student>.Create(
                students,
                totalCount,
                parameters.PageNumber,
                parameters.PageSize);
        }
    }
}
