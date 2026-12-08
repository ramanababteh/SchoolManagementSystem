using Core.Common.Pagination;
using Core.Enums;

namespace Core.DTOs.Employees
{
    public class EmployeeQueryParameters : PaginationParameters
    {
        public EmployeePosition? Position { get; set; }

        public bool? IsActive { get; set; }

        public string? Specialization { get; set; }
    }
}
