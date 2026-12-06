using System.ComponentModel.DataAnnotations;

namespace Core.DTOs.Grades
{
    public class UpdateGradeDto
    {
        [Range(typeof(decimal), "0", "999.99")]
        public decimal Score { get; set; }
    }
}
