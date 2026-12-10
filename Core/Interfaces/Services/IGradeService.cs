using Core.Common.Pagination;
using Core.DTOs.Grades;

namespace Core.Interfaces.Services
{
    public interface IGradeService
    {
        // TODO: Initially, until we add authentication & authorization, employee identity is passed as input.
        Task<GradeDto> CreateAsync(CreateGradeDto dto, int enteredByEmployeeId, CancellationToken cancellationToken = default);

        Task<GradeDto> GetByIdAsync(int id, CancellationToken cancellationToken = default);

        Task<PagedResult<GradeDto>> GetPagedAsync(GradeQueryParameters parameters, CancellationToken cancellationToken = default);

        // TODO: Initially, until we add authentication & authorization, employee identity is passed as input.
        Task<GradeDto> UpdateAsync(int id, UpdateGradeDto dto, int enteredByEmployeeId, CancellationToken cancellationToken = default);
    }
}
