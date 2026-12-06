using Core.DTOs.Assessments;
using Core.Models;

namespace Infrastructure.Mapping
{
    public static class AssessmentMapping
    {
        public static Assessment ToEntity(this CreateAssessmentDto dto)
        {
            return new Assessment
            {
                ClassSubjectId = dto.ClassSubjectId,
                Title = dto.Title,
                Type = dto.Type,
                MaxScore = dto.MaxScore,
                Weight = dto.Weight,
                AssessmentDate = dto.AssessmentDate!.Value
            };
        }

        public static void UpdateEntity(this Assessment assessment, UpdateAssessmentDto dto)
        {
            assessment.Title = dto.Title;
            assessment.Type = dto.Type;
            assessment.MaxScore = dto.MaxScore;
            assessment.Weight = dto.Weight;
            assessment.AssessmentDate = dto.AssessmentDate!.Value;
        }

        public static AssessmentDto ToDto(this Assessment assessment)
        {
            return new AssessmentDto
            {
                Id = assessment.Id,
                ClassSubjectId = assessment.ClassSubjectId,
                Title = assessment.Title,
                Type = assessment.Type,
                MaxScore = assessment.MaxScore,
                Weight = assessment.Weight,
                AssessmentDate = assessment.AssessmentDate
            };
        }
    }
}
