using Core.Common.Pagination;
using Core.DTOs.Payments;
using Core.Interfaces.Repositories;
using Core.Models;
using DataAccess.Context;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repositories
{
    public class PaymentRepository : IPaymentRepository
    {
        private readonly SchoolDbContext _context;

        public PaymentRepository(SchoolDbContext context)
        {
            _context = context;
        }

        public void Add(Payment payment)
        {
            _context.Payments.Add(payment);
        }

        public async Task<Payment?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            return await _context.Payments.FindAsync(new object?[] { id }, cancellationToken);
        }

        public async Task<decimal> GetTotalPaidAsync(int installmentId, CancellationToken cancellationToken = default)
        {
            return await _context.Payments.Where(p => p.InstallmentId == installmentId).SumAsync(p => p.Amount, cancellationToken);
        }

        public async Task<PagedResult<Payment>> GetPagedAsync(PaymentQueryParameters parameters, CancellationToken cancellationToken = default)
        {
            IQueryable<Payment> query = _context.Payments.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(parameters.SearchTerm))
            {
                query = query.Where(p => p.Installment.Enrollment.Student.FirstName.Contains(parameters.SearchTerm) || p.Installment.Enrollment.Student.LastName.Contains(parameters.SearchTerm) || p.Installment.Enrollment.Student.NationalId.Contains(parameters.SearchTerm));
            }

            if (parameters.InstallmentId.HasValue)
            {
                query = query.Where(p => p.InstallmentId == parameters.InstallmentId.Value);
            }

            if (parameters.SortDescending)
            {
                query = query.OrderByDescending(p => p.PaymentDate).ThenBy(p => p.Id);
            }
            else
            {
                query = query.OrderBy(p => p.PaymentDate).ThenBy(p => p.Id);
            }

            int totalCount = await query.CountAsync(cancellationToken);

            List<Payment> payments = await query
                .Skip((parameters.PageNumber - 1) * parameters.PageSize)
                .Take(parameters.PageSize)
                .ToListAsync(cancellationToken);

            return PagedResult<Payment>.Create(
                payments,
                totalCount,
                parameters.PageNumber, 
                parameters.PageSize);
        }
    }
}
