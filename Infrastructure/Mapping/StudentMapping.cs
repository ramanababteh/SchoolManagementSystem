using Core.DTOs.Students;
using Core.Models;

namespace Infrastructure.Mapping
{
    public static class StudentMapping
    {
        public static Student ToEntity(this CreateStudentDto dto)
        {
            return new Student
            {
                NationalId = dto.NationalId,
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                DateOfBirth = dto.DateOfBirth!.Value,
                Gender = dto.Gender,
                Address = dto.Address,
                GuardianId = dto.GuardianId,
                GuardianRelationship = dto.GuardianRelationship,
                AdmissionDate = dto.AdmissionDate!.Value
            };
        }

        public static void UpdateEntity(this Student student, UpdateStudentDto dto)
        {
            student.FirstName = dto.FirstName;
            student.LastName = dto.LastName;
            student.Address = dto.Address;
            student.GuardianId = dto.GuardianId;
            student.GuardianRelationship = dto.GuardianRelationship;
        }

        public static StudentDto ToDto(this Student student)
        {
            return new StudentDto
            {
                Id = student.Id,
                NationalId = student.NationalId,
                FirstName = student.FirstName,
                LastName = student.LastName,
                DateOfBirth = student.DateOfBirth,
                Gender = student.Gender,
                Address = student.Address,
                GuardianId = student.GuardianId,
                GuardianRelationship = student.GuardianRelationship,
                AdmissionDate = student.AdmissionDate,
                Status = student.Status
            };
        }
    }
}
