using Core.Common.Pagination;
using Core.DTOs.Employees;
using Core.Interfaces.Repositories;
using Core.Models;
using DataAccess.Context;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repositories
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly SchoolDbContext _context;

        public EmployeeRepository(SchoolDbContext context)
        {
            _context = context;
        }

        public void Add(Employee employee)
        {
            _context.Employees.Add(employee);
        }

        public async Task<Employee?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            return await _context.Employees.Include(e => e.User).FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
        }

        public async Task<bool> ExistsByNationalIdAsync(string nationalId, CancellationToken cancellationToken = default)
        {
            return await _context.Employees.AnyAsync(e => e.NationalId == nationalId, cancellationToken);
        }

        public async Task<bool> HasOperationalRecordsAsync(int employeeId, CancellationToken cancellationToken = default)
        {
            return await _context.Employees.AnyAsync(
                e => e.Id == employeeId &&
                (
                    e.ClassSubjects.Any() ||
                    e.RecordedAttendances.Any() ||
                    e.EnteredGrades.Any() ||
                    e.ApprovedEnrollments.Any() ||
                    e.ReceivedPayments.Any()
                ),
                cancellationToken);
        }

        public void Delete(Employee employee)
        {
            if (employee.User != null)
            {
                _context.Users.Remove(employee.User);
            }

            _context.Employees.Remove(employee);
        }

        public async Task<PagedResult<Employee>> GetPagedAsync(EmployeeQueryParameters parameters, CancellationToken cancellationToken = default)
        {
            IQueryable<Employee> query = _context.Employees.AsNoTracking().Include(e => e.User);

            if (!string.IsNullOrWhiteSpace(parameters.SearchTerm))
            {
                string searchTerm = parameters.SearchTerm.Trim();

                query = query.Where(e => e.FirstName.Contains(searchTerm) || e.LastName.Contains(searchTerm) || e.NationalId.Contains(searchTerm) || e.PhoneNumber.Contains(searchTerm));
            }

            if (parameters.Position.HasValue)
            {
                query = query.Where(e => e.Position == parameters.Position.Value);
            }

            if (parameters.IsActive.HasValue)
            {
                query = query.Where(e => e.IsActive == parameters.IsActive.Value);
            }

            if (!string.IsNullOrWhiteSpace(parameters.Specialization))
            {
                string specialization = parameters.Specialization.Trim();

                query = query.Where(e => e.Specialization != null && e.Specialization.Contains(specialization));
            }

            if (parameters.SortDescending)
            {
                query = query.OrderByDescending(e => e.FirstName).ThenByDescending(e => e.LastName).ThenBy(e => e.Id);
            }
            else
            {
                query = query.OrderBy(e => e.FirstName).ThenBy(e => e.LastName).ThenBy(e => e.Id);
            }

            int totalCount = await query.CountAsync(cancellationToken);

            List<Employee> employees = await query
                .Skip((parameters.PageNumber - 1) * parameters.PageSize)
                .Take(parameters.PageSize)
                .ToListAsync(cancellationToken);

            return PagedResult<Employee>.Create(
                employees,
                totalCount,
                parameters.PageNumber,
                parameters.PageSize);
        }
    }
}
