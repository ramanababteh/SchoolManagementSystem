using Core.DTOs.Employees;
using Core.Models;

namespace Infrastructure.Mapping
{
    public static class EmployeeMapping
    {
        public static Employee ToEntity(this CreateEmployeeDto dto)
        {
            return new Employee
            {
                NationalId = dto.NationalId,
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Gender = dto.Gender,
                PhoneNumber = dto.PhoneNumber,
                HireDate = dto.HireDate!.Value,
                Position = dto.Position,
                Specialization = dto.Specialization
            };
        }

        public static void UpdateEntity(this Employee employee, UpdateEmployeeDto dto)
        {
            employee.FirstName = dto.FirstName;
            employee.LastName = dto.LastName;
            employee.PhoneNumber = dto.PhoneNumber;
            employee.Position = dto.Position;
            employee.Specialization = dto.Specialization;
        }

        public static EmployeeDto ToDto(this Employee employee)
        {
            return new EmployeeDto
            {
                Id = employee.Id,
                NationalId = employee.NationalId,
                FirstName = employee.FirstName,
                LastName = employee.LastName,
                Gender = employee.Gender,
                PhoneNumber = employee.PhoneNumber,
                HireDate = employee.HireDate,
                Position = employee.Position,
                Specialization = employee.Specialization,
                IsActive = employee.IsActive,
                UserId = employee.User?.Id
            };
        }
    }
}
