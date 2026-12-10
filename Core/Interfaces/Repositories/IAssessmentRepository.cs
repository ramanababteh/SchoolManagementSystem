using Core.Common.Pagination;
using Core.DTOs.Assessments;
using Core.Models;

namespace Core.Interfaces.Repositories
{
    public interface IAssessmentRepository
    {
        void Add(Assessment assessment);

        Task<Assessment?> GetByIdAsync(int id, CancellationToken cancellationToken = default);


        Task<decimal> GetTotalWeightAsync(int classSubjectId, int? excludedAssessmentId = null, CancellationToken cancellationToken = default);

        Task<bool> HasGradesAboveScoreAsync(int assessmentId, decimal maxScore, CancellationToken cancellationToken = default);

        Task<bool> HasGradesAsync(int assessmentId, CancellationToken cancellationToken = default);

        void Delete(Assessment assessment);

        Task<PagedResult<Assessment>> GetPagedAsync(AssessmentQueryParameters parameters, CancellationToken cancellationToken = default);
    }
}
