using System.ComponentModel.DataAnnotations;

namespace Core.DTOs.ClassSubjects
{
    public class UpdateClassSubjectDto
    {
        [Range(1, int.MaxValue)]
        public int EmployeeId { get; set; }
    }
}
