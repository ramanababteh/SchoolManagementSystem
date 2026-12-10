using Core.Common.Pagination;
using Core.DTOs.Subjects;

namespace Core.Interfaces.Services
{
    public interface ISubjectService
    {
        Task<SubjectDto> CreateAsync(CreateSubjectDto dto, CancellationToken cancellationToken = default);
        Task<SubjectDto> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<PagedResult<SubjectDto>> GetPagedAsync(PaginationParameters parameters, CancellationToken cancellationToken = default);
        Task DeleteAsync(int id, CancellationToken cancellationToken = default);
    }
}
