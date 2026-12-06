using Core.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccess.Configurations
{
    public class EnrollmentConfiguration : IEntityTypeConfiguration<Enrollment>
    {
        public void Configure(EntityTypeBuilder<Enrollment> builder)
        {
            builder.ToTable("Enrollments", t =>
            {
                t.HasCheckConstraint("CK_Enrollments_FinalAverage", "[FinalAverage] IS NULL OR ([FinalAverage] >= 0 AND [FinalAverage] <= 100)");

                t.HasCheckConstraint("CK_Enrollments_Approval", "([ApprovedByEmployeeId] IS NULL AND [ApprovedAt] IS NULL) OR " + "([ApprovedByEmployeeId] IS NOT NULL AND [ApprovedAt] IS NOT NULL)");
            });

            builder.HasKey(e => e.Id);

            builder.Property(e => e.EnrollmentDate).IsRequired();

            builder.Property(e => e.Status).IsRequired();

            builder.Property(e => e.FinalAverage).HasPrecision(5, 2);

            builder.Property(e => e.ApprovedAt).IsRequired(false);

            builder.HasOne(e => e.Student).WithMany(s => s.Enrollments).HasForeignKey(e => e.StudentId).OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.Section).WithMany(s => s.Enrollments).HasForeignKey(e => e.SectionId).OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.ApprovedByEmployee).WithMany(emp => emp.ApprovedEnrollments).HasForeignKey(e => e.ApprovedByEmployeeId).OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(e => new { e.StudentId, e.SectionId }).IsUnique();
        }
    }
}
