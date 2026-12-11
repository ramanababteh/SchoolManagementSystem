using Core.Common.Exceptions;
using Core.Enums;

namespace Infrastructure.Mapping
{
    public static class UserRoleMapping
    {
        public static UserRole ToUserRole(this EmployeePosition position)
        {
            switch (position)
            {
                case EmployeePosition.Teacher:
                    return UserRole.Teacher;

                case EmployeePosition.Accountant:
                    return UserRole.Accountant;

                case EmployeePosition.Principal:
                case EmployeePosition.AdministrativeStaff:
                    return UserRole.Admin;

                default:
                    throw new BadRequestException("This employee position cannot have a user account.");
            }
        }
    }
}
