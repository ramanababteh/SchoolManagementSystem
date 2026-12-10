using Core.Common.Pagination;
using Core.DTOs.Enrollments;

namespace Core.Interfaces.Services
{
    public interface IEnrollmentService
    {
        Task<EnrollmentDto> CreateAsync(CreateEnrollmentDto dto, CancellationToken cancellationToken = default);

        Task<EnrollmentDto> GetByIdAsync(int id, CancellationToken cancellationToken = default);

        Task<PagedResult<EnrollmentDto>> GetPagedAsync(EnrollmentQueryParameters parameters, CancellationToken cancellationToken = default);

        Task<EnrollmentDto> CalculateFinalResultAsync(int id, CancellationToken cancellationToken = default);

        // TODO: Initially, until we add authentication & authorization, employee identity is passed as input.
        Task<EnrollmentDto> ApproveFinalResultAsync(int id, int approvedByEmployeeId, CancellationToken cancellationToken = default);

        Task DeleteAsync(int id, CancellationToken cancellationToken = default);
    }
}
