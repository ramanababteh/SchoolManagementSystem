using Core.Enums;
using System.ComponentModel.DataAnnotations;

namespace Core.DTOs.Students
{
    public class UpdateStudentStatusDto
    {
        [EnumDataType(typeof(StudentStatus))]
        public StudentStatus Status { get; set; }
    }
}
