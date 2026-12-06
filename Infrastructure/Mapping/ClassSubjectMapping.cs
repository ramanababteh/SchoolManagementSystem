using Core.DTOs.ClassSubjects;
using Core.Models;

namespace Infrastructure.Mapping
{
    public static class ClassSubjectMapping
    {
        public static ClassSubject ToEntity(this CreateClassSubjectDto dto)
        {
            return new ClassSubject
            {
                SubjectId = dto.SubjectId,
                SectionId = dto.SectionId,
                SemesterId = dto.SemesterId,
                EmployeeId = dto.EmployeeId
            };
        }

        public static void UpdateEntity(this ClassSubject classSubject, UpdateClassSubjectDto dto)
        {
            classSubject.EmployeeId = dto.EmployeeId;
        }

        public static ClassSubjectDto ToDto(this ClassSubject classSubject)
        {
            return new ClassSubjectDto
            {
                Id = classSubject.Id,
                SubjectId = classSubject.SubjectId,
                SectionId = classSubject.SectionId,
                SemesterId = classSubject.SemesterId,
                EmployeeId = classSubject.EmployeeId
            };
        }
    }
}
