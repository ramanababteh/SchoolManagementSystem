using Core.Enums;

namespace Core.Models
{
    public class Guardian
    {
        public int Id { get; set; }

        public string NationalId { get; set; } = string.Empty;

        public string FirstName { get; set; } = string.Empty;

        public string LastName { get; set; } = string.Empty;

        public string PhoneNumber { get; set; } = string.Empty;

        public Gender Gender { get; set; }

        // Navigation Property
        public ICollection<Student> Students { get; set; } = new List<Student>();
    }
}
