using Core.Common.Exceptions;
using Core.Common.Pagination;
using Core.DTOs.Users;
using Core.Interfaces.Repositories;
using Core.Interfaces.Services;
using Microsoft.AspNetCore.Identity;
using Core.Models;
using Infrastructure.Mapping;


namespace Infrastructure.Services
{
    public class UserService : IUserService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPasswordHasher<User> _passwordHasher;

        public UserService(IUnitOfWork unitOfWork, IPasswordHasher<User> passwordHasher)
        {
            _unitOfWork = unitOfWork;
            _passwordHasher = passwordHasher;
        }

        public async Task<UserDto> CreateAsync(CreateUserDto dto, CancellationToken cancellationToken = default)
        {
            var employee = await _unitOfWork.Employees.GetByIdAsync(dto.EmployeeId, cancellationToken);

            if (employee == null)
            {
                throw new NotFoundException($"Employee with ID {dto.EmployeeId} was not found.");
            }

            if (!employee.IsActive)
            {
                throw new ConflictException("A user account cannot be created for an inactive employee.");
            }

            var existingUser = await _unitOfWork.Users.GetByEmployeeIdAsync(dto.EmployeeId, cancellationToken);

            if (existingUser != null)
            {
                throw new ConflictException("This employee already has a user account.");
            }

            bool usernameExists = await _unitOfWork.Users.ExistsByUsernameAsync(dto.UserName, cancellationToken);

            if (usernameExists)
            {
                throw new ConflictException("This username is already in use.");
            }

            bool emailExists = await _unitOfWork.Users.ExistsByEmailAsync(dto.Email, cancellationToken);

            if (emailExists)
            {
                throw new ConflictException("This email is already in use.");
            }

            var user = new User
            {
                EmployeeId = dto.EmployeeId,
                UserName = dto.UserName,
                Email = dto.Email,
                Role = dto.Role,
                IsActive = true
            };

            user.PasswordHash = _passwordHasher.HashPassword(user, dto.Password);

            _unitOfWork.Users.Add(user);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return user.ToDto();
        }

        public async Task<UserDto> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var user = await _unitOfWork.Users.GetByIdAsync(id, cancellationToken);

            if (user == null)
            {
                throw new NotFoundException($"User with ID {id} was not found.");
            }

            return user.ToDto();
        }

        public async Task<PagedResult<UserDto>> GetPagedAsync(UserQueryParameters parameters, CancellationToken cancellationToken = default)
        {
            PagedResult<User> result = await _unitOfWork.Users.GetPagedAsync(parameters, cancellationToken);

            List<UserDto> users = result.Items.Select(user => user.ToDto()).ToList();

            return PagedResult<UserDto>.Create(users, result.TotalCount, parameters.PageNumber, parameters.PageSize);
        }

        public async Task<UserDto> UpdateAsync(int id, UpdateUserDto dto, CancellationToken cancellationToken = default)
        {
            var user = await _unitOfWork.Users.GetByIdAsync(id, cancellationToken);

            if (user == null)
            {
                throw new NotFoundException($"User with ID {id} was not found.");
            }

            var existingUsername = await _unitOfWork.Users.GetByUsernameAsync(dto.UserName, cancellationToken);

            if (existingUsername != null && existingUsername.Id != id)
            {
                throw new ConflictException("This username is already in use.");
            }

            var existingEmail = await _unitOfWork.Users.GetByEmailAsync(dto.Email, cancellationToken);

            if (existingEmail != null && existingEmail.Id != id)
            {
                throw new ConflictException("This email is already in use.");
            }

            user.UserName = dto.UserName;
            user.Email = dto.Email;
            user.Role = dto.Role;

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return user.ToDto();
        }

        public async Task ChangePasswordAsync(int id, ChangePasswordDto dto, CancellationToken cancellationToken = default)
        {
            var user = await _unitOfWork.Users.GetByIdAsync(id, cancellationToken);

            if (user == null)
            {
                throw new NotFoundException($"User with ID {id} was not found.");
            }

            PasswordVerificationResult verificationResult = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, dto.CurrentPassword);

            if (verificationResult == PasswordVerificationResult.Failed)
            {
                throw new BadRequestException("The current password is incorrect.");
            }

            user.PasswordHash = _passwordHasher.HashPassword(user, dto.NewPassword);

            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        public async Task<UserDto> DeactivateAsync(int id, CancellationToken cancellationToken = default)
        {
            var user = await _unitOfWork.Users.GetByIdAsync(id, cancellationToken);

            if (user == null)
            {
                throw new NotFoundException($"User with ID {id} was not found.");
            }

            user.IsActive = false;

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return user.ToDto();
        }

        public async Task<UserDto> ActivateAsync(int id, CancellationToken cancellationToken = default)
        {
            var user = await _unitOfWork.Users.GetByIdAsync(id, cancellationToken);

            if (user == null)
            {
                throw new NotFoundException($"User with ID {id} was not found.");
            }

            if (!user.Employee.IsActive)
            {
                throw new ConflictException("A user account cannot be activated while its employee is inactive.");
            }

            user.IsActive = true;

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return user.ToDto();
        }
    }
}
