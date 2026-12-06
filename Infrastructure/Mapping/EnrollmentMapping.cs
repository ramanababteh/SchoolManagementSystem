using Core.DTOs.Enrollments;
using Core.Models;

namespace Infrastructure.Mapping
{
    public static class EnrollmentMapping
    {
        public static Enrollment ToEntity(this CreateEnrollmentDto dto)
        {
            return new Enrollment
            {
                StudentId = dto.StudentId,
                SectionId = dto.SectionId,
                EnrollmentDate = dto.EnrollmentDate!.Value
            };
        }

        public static EnrollmentDto ToDto(this Enrollment enrollment)
        {
            return new EnrollmentDto
            {
                Id = enrollment.Id,
                StudentId = enrollment.StudentId,
                SectionId = enrollment.SectionId,
                EnrollmentDate = enrollment.EnrollmentDate,
                Status = enrollment.Status,
                FinalAverage = enrollment.FinalAverage,
                ResultStatus = enrollment.ResultStatus,
                ApprovedByEmployeeId = enrollment.ApprovedByEmployeeId,
                ApprovedAt = enrollment.ApprovedAt
            };
        }
    }
}
