using Core.Common.Pagination;
using Core.DTOs.Employees;
using Core.Models;

namespace Core.Interfaces.Repositories
{
    public interface IEmployeeRepository
    {
        void Add(Employee employee);

        Task<Employee?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

        Task<bool> ExistsByNationalIdAsync(string nationalId, CancellationToken cancellationToken = default);

        Task<bool> HasOperationalRecordsAsync(int employeeId, CancellationToken cancellationToken = default);

        void Delete(Employee employee);

        Task<PagedResult<Employee>> GetPagedAsync(EmployeeQueryParameters parameters, CancellationToken cancellationToken = default);
    }
}
