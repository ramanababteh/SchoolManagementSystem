using Core.Common.Pagination;
using Core.DTOs.Employees;

namespace Core.Interfaces.Services
{
    public interface IEmployeeService
    {
        Task<EmployeeDto> CreateAsync(CreateEmployeeDto dto, CancellationToken cancellationToken = default);

        Task<EmployeeDto> GetByIdAsync(int id, CancellationToken cancellationToken = default);

        Task<PagedResult<EmployeeDto>> GetPagedAsync(EmployeeQueryParameters parameters, CancellationToken cancellationToken = default);

        Task<EmployeeDto> UpdateAsync(int id, UpdateEmployeeDto dto, CancellationToken cancellationToken = default);

        Task<EmployeeDto> DeactivateAsync(int id, CancellationToken cancellationToken = default);

        Task<EmployeeDto> ActivateAsync(int id, CancellationToken cancellationToken = default);

        Task DeleteAsync(int id, CancellationToken cancellationToken = default);
    }
}
