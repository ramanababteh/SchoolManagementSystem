using Core.Common.Exceptions;
using Core.DTOs.Auth;
using Core.Interfaces.Repositories;
using Core.Interfaces.Services;
using Core.Models;
using Microsoft.AspNetCore.Identity;

namespace Infrastructure.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPasswordHasher<User> _passwordHasher;
        private readonly IJwtService _jwtService;

        public AuthService(IUnitOfWork unitOfWork, IPasswordHasher<User> passwordHasher, IJwtService jwtService)
        {
            _unitOfWork = unitOfWork;
            _passwordHasher = passwordHasher;
            _jwtService = jwtService;
        }

        public async Task<AuthResponseDto> LoginAsync(LoginDto dto, CancellationToken cancellationToken = default)
        {
            var user = await _unitOfWork.Users.GetByUsernameAsync(dto.UserName, cancellationToken);

            if (user == null)
            {
                throw new UnauthorizedException("Invalid username or password.");
            }

            PasswordVerificationResult verificationResult = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, dto.Password);

            if (verificationResult == PasswordVerificationResult.Failed)
            {
                throw new UnauthorizedException("Invalid username or password.");
            }

            if (!user.IsActive || !user.Employee.IsActive)
            {
                throw new UnauthorizedException("Invalid username or password.");
            }

            if (verificationResult == PasswordVerificationResult.SuccessRehashNeeded)
            {
                user.PasswordHash = _passwordHasher.HashPassword(user, dto.Password);

                await _unitOfWork.SaveChangesAsync(cancellationToken);
            }

            return _jwtService.GenerateAccessToken(user.Id, user.EmployeeId, user.UserName, user.Role);
        }
    }
}
