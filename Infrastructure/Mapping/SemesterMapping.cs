using Core.DTOs.Semesters;
using Core.Models;

namespace Infrastructure.Mapping
{
    public static class SemesterMapping
    {
        public static Semester ToEntity(this CreateSemesterDto dto)
        {
            return new Semester
            {
                AcademicYearId = dto.AcademicYearId,
                Name = dto.Name,
                StartDate = dto.StartDate!.Value,
                EndDate = dto.EndDate!.Value
            };
        }

        public static SemesterDto ToDto(this Semester semester)
        {
            return new SemesterDto
            {
                Id = semester.Id,
                AcademicYearId = semester.AcademicYearId,
                Name = semester.Name,
                StartDate = semester.StartDate,
                EndDate = semester.EndDate,
                Status = semester.Status
            };
        }
    }

}
