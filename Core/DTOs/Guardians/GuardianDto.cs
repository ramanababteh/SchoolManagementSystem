using Core.Enums;

namespace Core.DTOs.Guardians
{
    public class GuardianDto
    {
        public int Id { get; set; }

        public string NationalId { get; set; } = string.Empty;

        public string FirstName { get; set; } = string.Empty;

        public string LastName { get; set; } = string.Empty;

        public Gender Gender { get; set; }

        public string PhoneNumber { get; set; } = string.Empty;
    }
}
