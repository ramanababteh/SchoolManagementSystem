using Core.DTOs.Auth;
using Core.Enums;

namespace Core.Interfaces.Services
{
    public interface IJwtService
    {
        AuthResponseDto GenerateAccessToken(int userId, int employeeId, string userName, UserRole role);
    }
}
