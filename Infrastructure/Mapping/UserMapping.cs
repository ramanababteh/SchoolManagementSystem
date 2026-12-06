using Core.DTOs.Users;
using Core.Models;

namespace Infrastructure.Mapping
{
    public static class UserMapping
    {
        public static User ToEntity(this CreateUserDto dto, string passwordHash)
        {
            return new User
            {
                EmployeeId = dto.EmployeeId,
                UserName = dto.UserName,
                Email = dto.Email,
                PasswordHash = passwordHash,
                Role = dto.Role
            };
        }

        public static void UpdateEntity(this User user, UpdateUserDto dto)
        {
            user.UserName = dto.UserName;
            user.Email = dto.Email;
            user.Role = dto.Role;
        }

        public static UserDto ToDto(this User user)
        {
            return new UserDto
            {
                Id = user.Id,
                EmployeeId = user.EmployeeId,
                UserName = user.UserName,
                Email = user.Email,
                Role = user.Role,
                IsActive = user.IsActive
            };
        }
    }
}
