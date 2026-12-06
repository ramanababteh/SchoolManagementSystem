using Core.DTOs.Subjects;
using Core.Models;

namespace Infrastructure.Mapping
{
    public static class SubjectMapping
    {
        public static Subject ToEntity(this CreateSubjectDto dto)
        {
            return new Subject
            {
                Code = dto.Code,
                Name = dto.Name
            };
        }

        public static SubjectDto ToDto(this Subject subject)
        {
            return new SubjectDto
            {
                Id = subject.Id,
                Code = subject.Code,
                Name = subject.Name
            };
        }
    }
}
