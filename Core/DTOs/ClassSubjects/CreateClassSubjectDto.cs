using System.ComponentModel.DataAnnotations;

namespace Core.DTOs.ClassSubjects
{
    public class CreateClassSubjectDto
    {
        [Range(1, int.MaxValue)]
        public int SubjectId { get; set; }

        [Range(1, int.MaxValue)]
        public int SectionId { get; set; }

        [Range(1, int.MaxValue)]
        public int SemesterId { get; set; }

        [Range(1, int.MaxValue)]
        public int EmployeeId { get; set; }
    }
}
