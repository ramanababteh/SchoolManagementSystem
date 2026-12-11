using Core.Common.Exceptions;
using Core.Common.Pagination;
using Core.DTOs.Employees;
using Core.Interfaces.Repositories;
using Core.Interfaces.Services;
using Core.Models;
using Infrastructure.Mapping;

namespace Infrastructure.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IUnitOfWork _unitOfWork;

        public EmployeeService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<EmployeeDto> CreateAsync(CreateEmployeeDto dto, CancellationToken cancellationToken = default)
        {
            bool nationalIdExists = await _unitOfWork.Employees.ExistsByNationalIdAsync(dto.NationalId, cancellationToken);

            if (nationalIdExists)
            {
                throw new ConflictException("An employee with this National ID already exists.");
            }

            var employee = dto.ToEntity();

            employee.IsActive = true;

            _unitOfWork.Employees.Add(employee);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return employee.ToDto();
        }

        public async Task<EmployeeDto> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var employee = await _unitOfWork.Employees.GetByIdAsync(id, cancellationToken);

            if (employee == null)
            {
                throw new NotFoundException($"Employee with ID {id} was not found.");
            }

            return employee.ToDto();
        }

        public async Task<PagedResult<EmployeeDto>> GetPagedAsync(EmployeeQueryParameters parameters, CancellationToken cancellationToken = default)
        {
            PagedResult<Employee> result = await _unitOfWork.Employees.GetPagedAsync(parameters, cancellationToken);

            List<EmployeeDto> employees = result.Items.Select(employee => employee.ToDto()).ToList();

            return PagedResult<EmployeeDto>.Create(employees, result.TotalCount, parameters.PageNumber, parameters.PageSize);
        }

        public async Task<EmployeeDto> UpdateAsync(int id, UpdateEmployeeDto dto, CancellationToken cancellationToken = default)
        {
            var employee = await _unitOfWork.Employees.GetByIdAsync(id, cancellationToken);

            if (employee == null)
            {
                throw new NotFoundException($"Employee with ID {id} was not found.");
            }

            employee.UpdateEntity(dto);

            if (employee.User != null)
            {
                employee.User.Role = employee.Position.ToUserRole();
            }

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return employee.ToDto();
        }

        public async Task<EmployeeDto> DeactivateAsync(int id, CancellationToken cancellationToken = default)
        {
            var employee = await _unitOfWork.Employees.GetByIdAsync(id, cancellationToken);

            if (employee == null)
            {
                throw new NotFoundException($"Employee with ID {id} was not found.");
            }

            employee.IsActive = false;

            if (employee.User != null)
            {
                employee.User.IsActive = false;
            }

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return employee.ToDto();
        }

        public async Task<EmployeeDto> ActivateAsync(int id, CancellationToken cancellationToken = default)
        {
            var employee = await _unitOfWork.Employees.GetByIdAsync(id, cancellationToken);

            if (employee == null)
            {
                throw new NotFoundException($"Employee with ID {id} was not found.");
            }

            employee.IsActive = true;

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return employee.ToDto();
        }

        public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            var employee = await _unitOfWork.Employees.GetByIdAsync(id, cancellationToken);

            if (employee == null)
            {
                throw new NotFoundException($"Employee with ID {id} was not found.");
            }

            bool hasOperationalRecords = await _unitOfWork.Employees.HasOperationalRecordsAsync(id, cancellationToken);

            if (hasOperationalRecords)
            {
                throw new ConflictException("This employee cannot be deleted because they have operational records.");
            }

            _unitOfWork.Employees.Delete(employee);

            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}
