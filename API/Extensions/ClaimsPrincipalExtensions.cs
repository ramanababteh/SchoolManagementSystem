using Core.Common.Exceptions;
using System.Security.Claims;

namespace API.Extensions
{
    public static class ClaimsPrincipalExtensions
    {
        private const string EmployeeIdClaim = "EmployeeId";

        public static int GetUserId(this ClaimsPrincipal user)
        {
            string? userIdClaim = user.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(userIdClaim, out int userId))
            {
                throw new UnauthorizedException("User ID claim is missing or invalid.");
            }

            return userId;
        }

        public static int GetEmployeeId(this ClaimsPrincipal user)
        {
            string? employeeIdClaim = user.FindFirstValue(EmployeeIdClaim);

            if (!int.TryParse(employeeIdClaim, out int employeeId))
            {
                throw new UnauthorizedException("Employee ID claim is missing or invalid.");
            }

            return employeeId;
        }
    }
}
