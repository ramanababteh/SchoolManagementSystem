using Core.DTOs.Guardians;
using Core.Models;

namespace Infrastructure.Mapping
{
    public static class GuardianMapping
    {
        public static Guardian ToEntity(this CreateGuardianDto dto)
        {
            return new Guardian
            {
                NationalId = dto.NationalId,
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Gender = dto.Gender,
                PhoneNumber = dto.PhoneNumber
            };
        }

        public static void UpdateEntity(this Guardian guardian, UpdateGuardianDto dto)
        {
            guardian.FirstName = dto.FirstName;
            guardian.LastName = dto.LastName;
            guardian.PhoneNumber = dto.PhoneNumber;
        }

        public static GuardianDto ToDto(this Guardian guardian)
        {
            return new GuardianDto
            {
                Id = guardian.Id,
                NationalId = guardian.NationalId,
                FirstName = guardian.FirstName,
                LastName = guardian.LastName,
                Gender = guardian.Gender,
                PhoneNumber = guardian.PhoneNumber
            };
        }
    }
}
