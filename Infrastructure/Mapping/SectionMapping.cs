using Core.DTOs.Sections;
using Core.Models;

namespace Infrastructure.Mapping
{
    public static class SectionMapping
    {
        public static Section ToEntity(this CreateSectionDto dto)
        {
            return new Section
            {
                AcademicYearId = dto.AcademicYearId,
                Name = dto.Name,
                GradeLevel = dto.GradeLevel,
                Hall = dto.Hall,
                Capacity = dto.Capacity
            };
        }

        public static void UpdateEntity(this Section section, UpdateSectionDto dto)
        {
            section.Name = dto.Name;
            section.Hall = dto.Hall;
            section.Capacity = dto.Capacity;
        }

        public static SectionDto ToDto(this Section section)
        {
            return new SectionDto
            {
                Id = section.Id,
                AcademicYearId = section.AcademicYearId,
                Name = section.Name,
                GradeLevel = section.GradeLevel,
                Hall = section.Hall,
                Capacity = section.Capacity
            };
        }
    }
}
