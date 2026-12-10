using Core.Common.Pagination;
using Core.DTOs.Installments;
using Core.Interfaces.Repositories;
using Core.Models;
using DataAccess.Context;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repositories
{
    public class InstallmentRepository : IInstallmentRepository
    {
        private readonly SchoolDbContext _context;

        public InstallmentRepository(SchoolDbContext context)
        {
            _context = context;
        }

        public void Add(Installment installment)
        {
            _context.Installments.Add(installment);
        }

        public async Task<Installment?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            return await _context.Installments.FindAsync(new object?[] { id }, cancellationToken);
        }

        public async Task<bool> ExistsAsync(int enrollmentId, int installmentNumber, CancellationToken cancellationToken = default)
        {
            return await _context.Installments.AnyAsync(i => i.EnrollmentId == enrollmentId && i.InstallmentNumber == installmentNumber, cancellationToken);
        }

        public async Task<bool> HasPaymentsAsync(int installmentId, CancellationToken cancellationToken = default)
        {
            return await _context.Payments.AnyAsync(p => p.InstallmentId == installmentId, cancellationToken);
        }

        public void Delete(Installment installment)
        {
            _context.Installments.Remove(installment);
        }

        public async Task<PagedResult<Installment>> GetPagedAsync(InstallmentQueryParameters parameters, CancellationToken cancellationToken = default)
        {
            IQueryable<Installment> query = _context.Installments.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(parameters.SearchTerm))
            {
                query = query.Where(i => i.Enrollment.Student.FirstName.Contains(parameters.SearchTerm) || i.Enrollment.Student.LastName.Contains(parameters.SearchTerm) || i.Enrollment.Student.NationalId.Contains(parameters.SearchTerm));
            }

            if (parameters.EnrollmentId.HasValue)
            {
                query = query.Where(i => i.EnrollmentId == parameters.EnrollmentId.Value);
            }

            if (parameters.Status.HasValue)
            {
                query = query.Where(i => i.Status == parameters.Status.Value);
            }

            if (parameters.SortDescending)
            {
                query = query.OrderByDescending(i => i.DueDate).ThenBy(i => i.Id);
            }
            else
            {
                query = query.OrderBy(i => i.DueDate).ThenBy(i => i.Id);
            }

            int totalCount = await query.CountAsync(cancellationToken);

            List<Installment> installments = await query
                .Skip((parameters.PageNumber - 1) * parameters.PageSize)
                .Take(parameters.PageSize)
                .ToListAsync(cancellationToken);

            return PagedResult<Installment>.Create(
                installments,
                totalCount,
                parameters.PageNumber, 
                parameters.PageSize);
        }
    }
}
