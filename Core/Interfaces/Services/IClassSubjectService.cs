using Core.Common.Pagination;
using Core.DTOs.ClassSubjects;

namespace Core.Interfaces.Services
{
    public interface IClassSubjectService
    {
        Task<ClassSubjectDto> CreateAsync(CreateClassSubjectDto dto, CancellationToken cancellationToken = default);
        Task<ClassSubjectDto> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<PagedResult<ClassSubjectDto>> GetPagedAsync(ClassSubjectQueryParameters parameters, CancellationToken cancellationToken = default);
        Task<ClassSubjectDto> UpdateAsync(int id, UpdateClassSubjectDto dto, CancellationToken cancellationToken = default);
        Task DeleteAsync(int id, CancellationToken cancellationToken = default);
    }
}
