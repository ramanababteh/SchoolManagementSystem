using Core.Common.Pagination;
using Core.DTOs.Attendance;
using Core.Interfaces.Repositories;
using Core.Models;
using DataAccess.Context;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repositories
{
    public class AttendanceRepository : IAttendanceRepository
    {
        private readonly SchoolDbContext _context;

        public AttendanceRepository(SchoolDbContext context)
        {
            _context = context;
        }

        public void Add(Attendance attendance)
        {
            _context.Attendances.Add(attendance);
        }

        public async Task<Attendance?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            return await _context.Attendances.FindAsync(new object?[] { id }, cancellationToken);
        }

        public async Task<bool> ExistsAsync(int enrollmentId, DateOnly attendanceDate, CancellationToken cancellationToken = default)
        {
            return await _context.Attendances.AnyAsync(a => a.EnrollmentId == enrollmentId && a.AttendanceDate == attendanceDate, cancellationToken);
        }

        public async Task<PagedResult<Attendance>> GetPagedAsync(AttendanceQueryParameters parameters, CancellationToken cancellationToken = default)
        {
            IQueryable<Attendance> query = _context.Attendances.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(parameters.SearchTerm))
            {
                query = query.Where(a => a.Enrollment.Student.FirstName.Contains(parameters.SearchTerm) || a.Enrollment.Student.LastName.Contains(parameters.SearchTerm) || a.Enrollment.Student.NationalId.Contains(parameters.SearchTerm));
            }

            if (parameters.StudentId.HasValue)
            {
                query = query.Where(a => a.Enrollment.StudentId == parameters.StudentId.Value);
            }

            if (parameters.SectionId.HasValue)
            {
                query = query.Where(a => a.Enrollment.SectionId == parameters.SectionId.Value);
            }

            if (parameters.AttendanceDate.HasValue)
            {
                query = query.Where(a => a.AttendanceDate == parameters.AttendanceDate.Value);
            }

            if (parameters.Status.HasValue)
            {
                query = query.Where(a => a.Status == parameters.Status.Value);
            }

            if (parameters.SortDescending)
            {
                query = query.OrderByDescending(a => a.AttendanceDate).ThenBy(a => a.Id);
            }
            else
            {
                query = query.OrderBy(a => a.AttendanceDate).ThenBy(a => a.Id);
            }

            int totalCount = await query.CountAsync(cancellationToken);

            List<Attendance> attendances = await query
                .Skip((parameters.PageNumber - 1) * parameters.PageSize)
                .Take(parameters.PageSize)
                .ToListAsync(cancellationToken);

            return PagedResult<Attendance>.Create(
                attendances,
                totalCount,
                parameters.PageNumber, 
                parameters.PageSize);
        }
    }
}
