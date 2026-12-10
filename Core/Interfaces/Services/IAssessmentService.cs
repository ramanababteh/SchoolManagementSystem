using Core.Common.Pagination;
using Core.DTOs.Assessments;

namespace Core.Interfaces.Services
{
    public interface IAssessmentService
    {
        Task<AssessmentDto> CreateAsync(CreateAssessmentDto dto, CancellationToken cancellationToken = default);

        Task<AssessmentDto> GetByIdAsync(int id, CancellationToken cancellationToken = default);

        Task<PagedResult<AssessmentDto>> GetPagedAsync(AssessmentQueryParameters parameters, CancellationToken cancellationToken = default);

        Task<AssessmentDto> UpdateAsync(int id, UpdateAssessmentDto dto, CancellationToken cancellationToken = default);

        Task DeleteAsync(int id, CancellationToken cancellationToken = default);
    }
}
