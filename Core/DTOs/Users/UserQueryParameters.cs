using Core.Common.Pagination;
using Core.Enums;

namespace Core.DTOs.Users
{
    public class UserQueryParameters : PaginationParameters
    {
        public UserRole? Role { get; set; }

        public bool? IsActive { get; set; }
    }
}
