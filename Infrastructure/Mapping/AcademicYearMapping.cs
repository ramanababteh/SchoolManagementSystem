using Core.DTOs.AcademicYears;
using Core.Models;

namespace Infrastructure.Mapping
{
    public static class AcademicYearMapping
    {
        public static AcademicYear ToEntity(this CreateAcademicYearDto dto)
        {
            return new AcademicYear
            {
                Name = dto.Name,
                StartDate = dto.StartDate!.Value,
                EndDate = dto.EndDate!.Value
            };
        }

        public static AcademicYearDto ToDto(this AcademicYear academicYear)
        {
            return new AcademicYearDto
            {
                Id = academicYear.Id,
                Name = academicYear.Name,
                StartDate = academicYear.StartDate,
                EndDate = academicYear.EndDate,
                Status = academicYear.Status
            };
        }
    }
}
