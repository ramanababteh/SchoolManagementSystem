using Core.DTOs.Grades;
using Core.Models;

namespace Infrastructure.Mapping
{
    public static class GradeMapping
    {
        public static Grade ToEntity(this CreateGradeDto dto, int enteredByEmployeeId, DateTime enteredAt)
        {
            return new Grade
            {
                AssessmentId = dto.AssessmentId,
                EnrollmentId = dto.EnrollmentId,
                Score = dto.Score,
                EnteredByEmployeeId = enteredByEmployeeId,
                EnteredAt = enteredAt
            };
        }

        public static void UpdateEntity(this Grade grade, UpdateGradeDto dto)
        {
            grade.Score = dto.Score;
        }

        public static GradeDto ToDto(this Grade grade)
        {
            return new GradeDto
            {
                Id = grade.Id,
                AssessmentId = grade.AssessmentId,
                EnrollmentId = grade.EnrollmentId,
                Score = grade.Score,
                EnteredByEmployeeId = grade.EnteredByEmployeeId,
                EnteredAt = grade.EnteredAt
            };
        }
    }
}
