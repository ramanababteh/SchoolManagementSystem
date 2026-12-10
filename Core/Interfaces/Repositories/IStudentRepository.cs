using Core.Common.Pagination;
using Core.DTOs.Students;
using Core.Models;

namespace Core.Interfaces.Repositories
{
    public interface IStudentRepository
    {
        void Add(Student student);

        Task<Student?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

        Task<bool> ExistsByNationalIdAsync(string nationalId, CancellationToken cancellationToken = default);

        Task<bool> HasEnrollmentsAsync(int studentId, CancellationToken cancellationToken = default);

        Task<List<Enrollment>> GetActiveEnrollmentsAsync(int studentId, CancellationToken cancellationToken = default);

        void Delete(Student student);

        Task<PagedResult<Student>> GetPagedAsync(StudentQueryParameters parameters, CancellationToken cancellationToken = default);
    }
}
