using Core.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccess.Configurations
{
    public class AttendanceConfiguration : IEntityTypeConfiguration<Attendance>
    {
        public void Configure(EntityTypeBuilder<Attendance> builder)
        {
            builder.ToTable("Attendance");

            builder.HasKey(a => a.Id);

            builder.Property(a => a.AttendanceDate).IsRequired();

            builder.Property(a => a.Status).IsRequired();

            builder.HasOne(a => a.Enrollment).WithMany(e => e.Attendances).HasForeignKey(a => a.EnrollmentId).OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(a => a.RecordedByEmployee).WithMany(e => e.RecordedAttendances).HasForeignKey(a => a.RecordedByEmployeeId).OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(a => new { a.EnrollmentId, a.AttendanceDate }).IsUnique();
        }
    }
}
