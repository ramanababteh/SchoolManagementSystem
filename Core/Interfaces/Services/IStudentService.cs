using Core.Common.Pagination;
using Core.DTOs.Students;

namespace Core.Interfaces.Services
{
    public interface IStudentService
    {
        Task<StudentDto> CreateAsync(CreateStudentDto dto, CancellationToken cancellationToken = default);

        Task<StudentDto> GetByIdAsync(int id, CancellationToken cancellationToken = default);

        Task<PagedResult<StudentDto>> GetPagedAsync(StudentQueryParameters parameters, CancellationToken cancellationToken = default);

        Task<StudentDto> UpdateAsync(int id, UpdateStudentDto dto, CancellationToken cancellationToken = default);

        Task UpdateStatusAsync(int id, UpdateStudentStatusDto dto, CancellationToken cancellationToken = default);

        Task DeleteAsync(int id, CancellationToken cancellationToken = default);
    }
}
