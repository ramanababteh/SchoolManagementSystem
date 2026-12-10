using Core.Enums;
using System.ComponentModel.DataAnnotations;

namespace Core.DTOs.Semesters
{
    public class UpdateSemesterStatusDto
    {
        [EnumDataType(typeof(AcademicPeriodStatus))]
        public AcademicPeriodStatus Status { get; set; }
    }
}
