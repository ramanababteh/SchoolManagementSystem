using Core.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccess.Configurations
{
    public class GradeConfiguration : IEntityTypeConfiguration<Grade>
    {
        public void Configure(EntityTypeBuilder<Grade> builder)
        {
            builder.ToTable("Grades", t =>
            {
                t.HasCheckConstraint("CK_Grades_Score", "[Score] >= 0");
            });

            builder.HasKey(g => g.Id);

            builder.Property(g => g.Score).HasPrecision(5, 2).IsRequired();

            builder.Property(g => g.EnteredAt).IsRequired();

            builder.HasOne(g => g.Assessment).WithMany(a => a.Grades).HasForeignKey(g => g.AssessmentId).OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(g => g.Enrollment).WithMany(e => e.Grades).HasForeignKey(g => g.EnrollmentId).OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(g => g.EnteredByEmployee).WithMany(e => e.EnteredGrades).HasForeignKey(g => g.EnteredByEmployeeId).OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(g => new { g.AssessmentId, g.EnrollmentId }).IsUnique();
        }
    }
}
