using Core.Common.Pagination;
using Core.DTOs.Users;

namespace Core.Interfaces.Services
{
    public interface IUserService
    {
        Task<UserDto> CreateAsync(CreateUserDto dto, CancellationToken cancellationToken = default);
        Task<UserDto> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<PagedResult<UserDto>> GetPagedAsync(UserQueryParameters parameters, CancellationToken cancellationToken = default);
        Task<UserDto> UpdateAsync(int id, UpdateUserDto dto, CancellationToken cancellationToken = default);
        Task ChangePasswordAsync(int id, ChangePasswordDto dto, CancellationToken cancellationToken = default);
        Task<UserDto> DeactivateAsync(int id, CancellationToken cancellationToken = default);
        Task<UserDto> ActivateAsync(int id, CancellationToken cancellationToken = default);
    }
}
